using FileSharingPlatform.Dtos;
using FileSharingPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FileSharingPlatform.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existing = await _userService.GetByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest("Email already exists");

            var user = await _userService.CreateAsync(dto.Email, dto.Password, dto.FullName);
            return Ok(new { user.Id, user.Email });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (userId == null) return Unauthorized();

            var user = await _userService.GetByEmailAsync(User.FindFirstValue(JwtRegisteredClaimNames.Email));
            if (user == null) return NotFound();

            // حساب الـ storage used
            long storageUsed = user.Files.Sum(f => f.Size);

            return Ok(new
            {
                user.Id,
                user.Email,
                user.FullName,
                StorageUsed = storageUsed,
                CreatedAt = user.CreatedAt
            });
        }
    }
}
