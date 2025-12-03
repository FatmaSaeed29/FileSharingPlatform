using FileSharingPlatform.Models;

namespace FileSharingPlatform.Services
{
    public interface IFolderService
    {

        Task<Folder> CreateFolderAsync(string name, Guid? parentId, Guid ownerId);
        Task<IEnumerable<object>> GetFolderItemsAsync(Guid folderId, Guid ownerId, int page = 1, int pageSize = 50, string sortBy = "name", string order = "asc");
    }
}
