using FileSharingPlatform.Data;
using Microsoft.EntityFrameworkCore;
using File = FileSharingPlatform.Models.File;


namespace FileSharingPlatform.Services
{
    public class FileService:IFileService
    {
        private readonly AppDbContext _db;

        public FileService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<File> UploadFileAsync(IFormFile file, Guid? folderId, Guid ownerId, string basePath)
        {
            if (folderId.HasValue)
            {
                var folder = await _db.Folders.FindAsync(folderId.Value);
                if (folder == null) throw new Exception("Folder not found");
                if (folder.OwnerId != ownerId) throw new Exception("Not owner of folder");
            }

            if (file.Length > 10 * 1024 * 1024) throw new Exception("File too large");

            var allowed = new[] { ".png", ".jpg", ".jpeg", ".pdf", ".xlsx", ".zip", ".rar" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowed.Contains(ext)) throw new Exception("File type not allowed");

            var exists = await _db.Files.AnyAsync(f => f.OwnerId == ownerId && f.FolderId == folderId && f.Name == file.FileName);
            if (exists) throw new Exception("File name already exists");

            var savePath = Path.Combine(basePath, ownerId.ToString());
            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
            var filePath = Path.Combine(savePath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileModel = new File
            {
                Name = file.Name,
                FilePath = filePath,
                Size = file.Length,
                ContentType = file.ContentType,
                OwnerId = ownerId,
                FolderId = folderId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Files.Add(fileModel);
            await _db.SaveChangesAsync();
            return fileModel;
        }

        public async Task<File> GetFileAsync(Guid fileId, Guid ownerId)
        {
            var file = await _db.Files.FindAsync(fileId);
            if (file == null || file.OwnerId != ownerId) throw new Exception("File not found or not owner");
            return file;
        }
    }
}
