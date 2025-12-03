using FileSharingPlatform.Dtos;
using FileSharingPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FileSharingPlatform.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/folders")]
    public class FolderController : ControllerBase
    {
        private readonly IFolderService _service;
        public FolderController(IFolderService service) => _service = service;
        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        [HttpPost]
        public async Task<IActionResult> CreateFolder(CreateFolderDto dto)
        {
            var folder = await _service.CreateFolderAsync(dto.Name, dto.ParentFolderId, GetUserId());
            return Ok(new { folder.Id, folder.Name, folder.CreatedAt });
        }

        [HttpGet("{folderId}/items")]
        public async Task<IActionResult> GetItems(Guid folderId)
        {
            var items = await _service.GetFolderItemsAsync(folderId, GetUserId());
            return Ok(items);
        }
    }

}
