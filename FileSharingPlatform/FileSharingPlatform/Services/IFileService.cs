using File = FileSharingPlatform.Models.File;


namespace FileSharingPlatform.Services
{
    public interface IFileService
    {
        Task<File> UploadFileAsync(IFormFile file, Guid? folderId, Guid ownerId, string basePath);
        Task<File> GetFileAsync(Guid fileId, Guid ownerId);
    }
}
