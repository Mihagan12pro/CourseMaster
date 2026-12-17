using CourseMaster.Application;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Handlers.Download;
using CourseMaster.Application.Files.Handlers.GetAdderFiles;
using CourseMaster.Application.Files.Handlers.GetFile;
using CourseMaster.Application.Files.Handlers.ModerateFile;
using CourseMaster.Application.Files.Handlers.SendForModeration;
using CourseMaster.Shared;
using FileSignatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        [Authorize(Roles = "Teacher")]
        [HttpGet("{id}/send")]
        public async Task<IActionResult> GetAddersFilesAsync(
            [FromServices] ICommandHandler<SendFileForModerationCommand> commandHandler,
            [FromRoute] Guid id,
            CancellationToken token)
        {
            await commandHandler.HandleAsync(
                new SendFileForModerationCommand(id),
                token
            );

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/moderate")]
        public async Task<IActionResult> ModerateAsync(
            [FromServices] ICommandHandler<ModerateFileCommand> commandHandler,
            [FromRoute] Guid id,
            [FromBody] bool isAccepted,
            CancellationToken token)
        {
            await commandHandler.HandleAsync(
                new ModerateFileCommand(id, isAccepted),
                token
            );

            return Ok();
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("your")]
        public async Task<IActionResult> GetAddersFilesAsync(
            [FromServices] ICommandHandler<GetAdderFilesCommand, PaginatedCourseFilesDto> commandHandler,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                new GetAdderFilesCommand(
                    new Pagination(
                        page, 
                        pageSize
                    )
                ),
                token
            );

            return Ok(result);
        }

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
