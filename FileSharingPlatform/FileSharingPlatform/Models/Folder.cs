using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace FileSharingPlatform.Models
{
    public class Folder
    {
        public Guid Id { get; set; }

        [Required, StringLength(255, MinimumLength = 1)]
        public string Name { get; set; }
        public Guid? ParentFolderId { get; set; }
        public Guid OwnerId { get; set; }           // user who created the folder
        public DateTime CreatedAt { get; set; }
        public User User { get; set; }
        public ICollection<Folder> Children { get; set; } = new List<Folder>();
        public ICollection<File> Files { get; set; } = new List<File>();
    }
}
