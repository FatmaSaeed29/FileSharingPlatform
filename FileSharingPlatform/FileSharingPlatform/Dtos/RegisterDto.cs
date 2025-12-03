using System.ComponentModel.DataAnnotations;

namespace FileSharingPlatform.Dtos
{
    public class RegisterDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(8)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one number.")]
        public string Password { get; set; } = null!;

        [Required, StringLength(200)]
        public string FullName { get; set; } = null!;
    }
}
