using FileSharingPlatform.Data;
using FileSharingPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace FileSharingPlatform.Services
{
    public class ShareLinkService:IShareLinkService
    {
        private readonly AppDbContext _db;

        public ShareLinkService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PublicShareLink> CreateLinkAsync(Guid itemId, string itemType, Guid ownerId, int? expireDays = null, string? password = null)
        {
            // Disable previous links
            var oldLink = await _db.PublicShareLinks.FirstOrDefaultAsync(l => l.ItemId == itemId && l.IsActive);
            if (oldLink != null)
            {
                oldLink.IsActive = false;
            }

            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("=", "").Replace("+", "").Replace("/", "");
            var link = new PublicShareLink
            {
                Token = token,
                ItemId = itemId,
                ItemType = itemType,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(expireDays ?? 7),
                IsActive = true,
                PasswordHash = password // simplified: store plain text for now
            };

            _db.PublicShareLinks.Add(link);
            await _db.SaveChangesAsync();
            return link;
        }

        public async Task<PublicShareLink?> GetValidLinkAsync(string token, string? password = null)
        {
            var link = await _db.PublicShareLinks.FirstOrDefaultAsync(l => l.Token == token && l.IsActive);
            if (link == null) return null;
            if (link.ExpiresAt < DateTime.UtcNow) return null;
            if (!string.IsNullOrEmpty(link.PasswordHash) && link.PasswordHash != password) return null;

            // Log access
            _db.AccessLogs.Add(new AccessLog
            {
                ShareLinkId = link.Id,
                AccessedAt = DateTime.UtcNow,
                RemoteIp = "", // simplified
                UserAgent = ""
            });
            await _db.SaveChangesAsync();

            return link;
        }

        public async Task DisableLinkAsync(Guid linkId, Guid ownerId)
        {
            var link = await _db.PublicShareLinks.FirstOrDefaultAsync(l => l.Id == linkId && l.OwnerId == ownerId);
            if (link == null) throw new Exception("Not found or not owner");
            link.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }
}
    