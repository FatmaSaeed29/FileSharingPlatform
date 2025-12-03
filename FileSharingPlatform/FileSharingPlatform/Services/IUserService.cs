using FileSharingPlatform.Models;

namespace FileSharingPlatform.Services
{
    public interface IUserService
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> CreateAsync(string email, string password, string fullName);
        Task<bool> ValidatePasswordAsync(User user, string password);
        Task UpdateLastLoginAsync(User user);
    }
}
