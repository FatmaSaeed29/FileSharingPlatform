using FileSharingPlatform.Data;
using FileSharingPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FileSharingPlatform.Services
{
    public class UserService: IUserService
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher<User> _hasher;

        public UserService(AppDbContext db)
        {
            _db = db;
            _hasher = new PasswordHasher<User>();
        }

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.SingleOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        public async Task<User> CreateAsync(string email, string password, string fullName)
        {
            var user = new User { Email = email.ToLower(), FullName = fullName };
            user.PasswordHash = _hasher.HashPassword(user, password);
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public Task<bool> ValidatePasswordAsync(User user, string password)
        {
            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return Task.FromResult(result != PasswordVerificationResult.Failed);
        }

        public async Task UpdateLastLoginAsync(User user)
        {
            user.LastLoginAt = DateTime.UtcNow;
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
    }
}
