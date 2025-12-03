using System.ComponentModel.DataAnnotations;

namespace FileSharingPlatform.Models
{
    public class File
    {
        public Guid Id { get; set; }

        [Required, StringLength(500)]
        public string Name { get; set; }

        [Required, StringLength(2000)]
        public string FilePath { get; set; } 
        public long Size { get; set; }        
        public string ContentType { get; set; } 
        public Guid OwnerId { get; set; }      
        public Guid? FolderId { get; set; } 
        public DateTime CreatedAt { get; set; }
        public string PublicLink { get; set; } 
        public User Owner { get; set; }
        public Folder? Folder { get; set; }
    }
}
