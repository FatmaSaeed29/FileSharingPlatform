namespace FileSharingPlatform.Models
{
    public class PublicShareLink
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Token { get; set; } = null!;
        public Guid ItemId { get; set; } // file or folder id
        public string ItemType { get; set; } = null!; // file or folder
        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string? PasswordHash { get; set; }          
    }
}
