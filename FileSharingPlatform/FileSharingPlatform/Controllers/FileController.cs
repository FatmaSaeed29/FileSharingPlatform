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
    [Route("api/files")]
    public class FileController : ControllerBase
    {
        private readonly IFileService _service;
        private readonly IWebHostEnvironment _env;
        public FileController(IFileService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }
        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file, Guid? folderId)
        {
            var f = await _service.UploadFileAsync(file, folderId, GetUserId(), _env.ContentRootPath + "/Uploads");
            return Ok(new { f.Id, f.Name, f.Size, f.ContentType, f.CreatedAt });
        }

        [HttpGet("{fileId}/download")]
        public async Task<IActionResult> Download(Guid fileId)
        {
            var f = await _service.GetFileAsync(fileId, GetUserId());
            var stream = new FileStream(f.FilePath, FileMode.Open, FileAccess.Read);
            return File(stream, f.ContentType, f.Name);
        }
    }

}
