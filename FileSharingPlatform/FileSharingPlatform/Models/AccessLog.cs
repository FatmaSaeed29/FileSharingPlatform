namespace FileSharingPlatform.Models
{
    public class AccessLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ShareLinkId { get; set; }
        public PublicShareLink ShareLink { get; set; } = null!;
        public DateTime AccessedAt { get; set; } = DateTime.UtcNow;
        public string? RemoteIp { get; set; }
        public string? UserAgent { get; set; }
    }
}
