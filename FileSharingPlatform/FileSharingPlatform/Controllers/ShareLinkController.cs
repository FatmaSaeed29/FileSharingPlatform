using FileSharingPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FileSharingPlatform.Controllers
{
    [ApiController]
    [Route("api")]
    public class ShareLinkController : ControllerBase
    {
        private readonly IShareLinkService _service;
        public ShareLinkController(IShareLinkService service) => _service = service;

        [Authorize]
        [HttpPost("files/{fileId}/share/link")]
        public async Task<IActionResult> ShareFile(Guid fileId, int? expireDays, string? password)
        {
            var ownerId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
            var link = await _service.CreateLinkAsync(fileId, "file", ownerId, expireDays, password);
            return Ok(new { link.Token, link.ExpiresAt });
        }

        [Authorize]
        [HttpPost("folders/{folderId}/share/link")]
        public async Task<IActionResult> ShareFolder(Guid folderId, int? expireDays, string? password)
        {
            var ownerId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
            var link = await _service.CreateLinkAsync(folderId, "folder", ownerId, expireDays, password);
            return Ok(new { link.Token, link.ExpiresAt });
        }

        [HttpGet("public/share/{token}")]
        public async Task<IActionResult> GetPublic(string token, string? password)
        {
            var link = await _service.GetValidLinkAsync(token, password);
            if (link == null) return NotFound("Invalid or expired link");
            return Ok(new { link.ItemId, link.ItemType });
        }

        [HttpDelete("shares/links/{linkId}")]
        [Authorize]
        public async Task<IActionResult> DisableLink(Guid linkId)
        {
            var ownerId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
            await _service.DisableLinkAsync(linkId, ownerId);
            return NoContent();
        }
    }

}
