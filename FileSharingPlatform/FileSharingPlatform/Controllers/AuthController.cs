using FileSharingPlatform.Dtos;
using FileSharingPlatform.Services;
using FileSharingPlatform.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace FileSharingPlatform.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtHelper _jwt;

        public AuthController(IUserService userService, JwtHelper jwt)
        {
            _userService = userService;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existing = await _userService.GetByEmailAsync(dto.Email);
            if (existing != null) return BadRequest("Email already exists");

            var user = await _userService.CreateAsync(dto.Email, dto.Password, dto.FullName);
            return Ok(new { user.Id, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userService.GetByEmailAsync(dto.Email);
            if (user == null) return Unauthorized("Invalid credentials");

            var valid = await _userService.ValidatePasswordAsync(user, dto.Password);
            if (!valid) return Unauthorized("Invalid credentials");

            await _userService.UpdateLastLoginAsync(user);
            var token = _jwt.GenerateToken(user.Id, user.Email);
            return Ok(new { token });
        }
    }
}
