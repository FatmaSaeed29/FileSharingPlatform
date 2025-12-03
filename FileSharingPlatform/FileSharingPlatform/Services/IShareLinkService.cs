using FileSharingPlatform.Models;

namespace FileSharingPlatform.Services
{
    public interface IShareLinkService
    {
        Task<PublicShareLink> CreateLinkAsync(Guid itemId, string itemType, Guid ownerId, int? expireDays = null, string? password = null);
        Task<PublicShareLink?> GetValidLinkAsync(string token, string? password = null);
        Task DisableLinkAsync(Guid linkId, Guid ownerId);
    }
}
