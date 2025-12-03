using FileSharingPlatform.Data;
using FileSharingPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace FileSharingPlatform.Services
{
    public class FolderService: IFolderService
    {
        private readonly AppDbContext _db;

        public FolderService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Folder> CreateFolderAsync(string name, Guid? parentId, Guid ownerId)
        {
            if (parentId.HasValue)
            {
                var parent = await _db.Folders.FindAsync(parentId.Value);
                if (parent == null) throw new Exception("Parent folder not found");
                if (parent.OwnerId != ownerId) throw new Exception("Not owner of parent");

                // depth check
                int depth = 1;
                var current = parent;
                while (current.ParentFolderId.HasValue)
                {
                    depth++;
                    current = await _db.Folders.FindAsync(current.ParentFolderId.Value);
                    if (depth >= 10) throw new Exception("Max folder depth reached");
                }
            }

            // unique name
            var exists = await _db.Folders.AnyAsync(f => f.OwnerId == ownerId && f.ParentFolderId == parentId && f.Name == name);
            if (exists) throw new Exception("Folder name already exists");

            var folder = new Folder
            {
                Name = name,
                ParentFolderId = parentId,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Folders.Add(folder);
            await _db.SaveChangesAsync();
            return folder;
        }

        public async Task<IEnumerable<object>> GetFolderItemsAsync(Guid folderId, Guid ownerId, int page = 1, int pageSize = 50, string sortBy = "name", string order = "asc")
        {
            var folder = await _db.Folders.FindAsync(folderId);
            if (folder == null || folder.OwnerId != ownerId) throw new Exception("Folder not found or not owner");

            var foldersQuery = _db.Folders.Where(f => f.ParentFolderId == folderId && f.OwnerId == ownerId);
            var filesQuery = _db.Files.Where(f => f.FolderId == folderId && f.OwnerId == ownerId);

            var foldersList = foldersQuery.Select(f => new
            {
                f.Id,
                f.Name,
                Type = "folder",
                ModifiedAt = f.CreatedAt
            }).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var filesList = filesQuery.Select(f => new
            {
                f.Id,
                f.Name,
                Type = "file",
                ModifiedAt = f.CreatedAt
            }).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return foldersList.Concat(filesList).OrderBy(i => i.Type == "file").ToList();
        }
    }
}

