using System.ComponentModel.DataAnnotations;

namespace FileSharingPlatform.Dtos
{
    public class CreateFolderDto
    {
        [Required, StringLength(255, MinimumLength = 1)]
        public string Name { get; set; } = null!;
        public Guid? ParentFolderId { get; set; }
    }
}
