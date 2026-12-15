using CourseMaster.Application;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Handlers.Download;
using CourseMaster.Application.Files.Handlers.GetFile;
using FileSignatures;
using FileSignatures.Formats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(
            [FromServices]ICommandHandler<GetFileCommand, GetFileDto> commandHandler,
            [FromRoute] Guid id,
            CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                new GetFileCommand(id),
                token
            );

            return Ok(result);
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadAsync(
             [FromServices] ICommandHandler<DownloadFileCommand, DownloadFileDto> commandHandler,
             [FromServices] IFileFormatInspector inspector,
             [FromRoute] Guid id,
             CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                new DownloadFileCommand(id),
                token
            );

            if (!System.IO.File.Exists(result.Path))
                return NotFound();

            using var stream = System.IO.File.OpenRead(result.Path);

            var format = inspector.DetermineFileFormat(stream);

            if (format is null)
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);

            return PhysicalFile(
                result.Path,
                format.MediaType,
                Path.GetFileName(result.Path)
            );
        }
    }
}
