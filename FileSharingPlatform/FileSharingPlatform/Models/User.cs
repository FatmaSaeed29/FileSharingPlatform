using Microsoft.AspNetCore.Mvc.Filters;

namespace FileSharingPlatform.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set;}
        public ICollection<Folder> Folders { get; set; } = new List<Folder>();
        public ICollection<File> Files { get; set; } = new List<File>();
        public ICollection<PublicShareLink> ShareLinks { get; set; } = new List<PublicShareLink>();
    }
}
