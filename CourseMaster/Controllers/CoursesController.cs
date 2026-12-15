using CourseMaster.Application;
using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Handlers.AddCoauthor;
using CourseMaster.Application.Courses.Handlers.Create;
using CourseMaster.Application.Courses.Handlers.EditCard;
using CourseMaster.Application.Courses.Handlers.GetAll;
using CourseMaster.Application.Courses.Handlers.GetAuthorsCourses;
using CourseMaster.Application.Courses.Handlers.GetCard;
using CourseMaster.Application.Courses.Handlers.GetLastModerated;
using CourseMaster.Application.Courses.Handlers.GetPending;
using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Application.Courses.Handlers.Resubmit;
using CourseMaster.Application.Courses.Handlers.Send;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Handlers.AddFile;
using CourseMaster.Application.Files.Handlers.GetFilesByCourse;
using CourseMaster.Shared;
using CourseMaster.Shared.AspNet.Services.Files;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        [Authorize(Roles = "Teacher")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(
            [FromServices] ICommandHandler<CreateCourseCommand, Guid> commandHandler, 
            CancellationToken token)
        {
            Guid id = await commandHandler.HandleAsync(new CreateCourseCommand(), token);

            return Created($"{Request.Path}/{id}", id);
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("published")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromServices] ICommandHandler<GetAllCommand, PaginatedCourcesDto> commandHandler,
            CancellationToken token)
        {
            Pagination pagination = new Pagination(
                page,
                pageSize
            );

            var courses = await commandHandler.HandleAsync(
                new GetAllCommand(pagination),
                token
            );

            return Ok(courses);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromServices] ICommandHandler<GetPendingCoursesCommand, PaginatedCourcesDto> commandHandler,
            CancellationToken token)
        {
            Pagination pagination = new Pagination(
                page,
                pageSize
            );

            var courses = await commandHandler.HandleAsync(
                new GetPendingCoursesCommand(pagination),
                token
            );

            return Ok(courses);
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("{id}/card/read")]
        public async Task<IActionResult> GetCardAsync(
            [FromRoute] Guid id,
            [FromServices] ICommandHandler<GetCourseCardCommand, GetCourseCardDto> commandHandler,
            CancellationToken token)
        {
            GetCourseCardDto card = await commandHandler.HandleAsync(
                new GetCourseCardCommand(id),
                token);

            return Ok(card);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("{id}/card/edit")]
        public async Task<IActionResult> EditCardAsync(
            [FromServices] ICommandHandler<EditCardCommand> commandHandler,
            [FromRoute] Guid id,
            [FromBody] CourseCardAttributesDto courseCardDto,
            CancellationToken token)
        {
            var command = new EditCardCommand(
                id, 
                courseCardDto.Title, 
                courseCardDto.Desctiption
            );
            await commandHandler.HandleAsync(command, token);

            return Ok();
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("{id}/card/send")]
        public async Task<IActionResult> SendCardAsync(
            [FromServices] ICommandHandler<SendCourseCommand> commandHandler,
            [FromRoute] Guid id,
            CancellationToken token)
        {
            var command = new SendCourseCommand(id);
            await commandHandler.HandleAsync(command, token);

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/card/moderate")]
        public async Task<IActionResult> ModerateCardAsync(
            [FromServices] ICommandHandler<ModerateCommand> commandHandler,
            [FromRoute] Guid id,
            [FromBody] ModerateDto moderateDto,
            CancellationToken token)
        {
            var command = new ModerateCommand(
                id, 
                moderateDto.IsAccepted, 
                moderateDto.Comment
            );
            await commandHandler.HandleAsync(command, token);

            return Ok();
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("moderated/{id}/last")]
        public async Task<IActionResult> GetLastModeratedAsync(
            [FromServices] ICommandHandler<GetLastModeratedCommand, GetModerationSolutionDto> commandHandler,
            [FromRoute] Guid id, 
            CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                new GetLastModeratedCommand(id),
                token
            );

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("moderated/{id}/reopen")]
        public async Task<IActionResult> ReopenCardAsync(
            [FromServices] ICommandHandler<ResubmitCommand> commandHandler,
            [FromRoute] Guid id,
            CancellationToken token)
        {
            await commandHandler.HandleAsync(new ResubmitCommand(id), token);

            return Ok();
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("{id}/files/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddFilesAsync(
            [FromServices] ICommandHandler<AddFileCommand, Guid> commandHandler,
            [FromServices] IFilesService service,
            [FromRoute] Guid id,
            IFormFile file,
            CancellationToken token)
        {
            string path = await service.SaveAsync(
                file, 
                token
            );

            Guid fileId = await commandHandler.HandleAsync(
                new AddFileCommand(
                    id,
                    path, 
                    file.FileName
                ), 
                token
            );

            return Created($"api/files/{fileId}", fileId);
        }

        [Authorize(Roles = "Teacher, Admin")]
        [HttpGet("{id}/files")]
        public async Task<IActionResult> GetCourseFiles(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromRoute] Guid id,
            [FromServices] ICommandHandler<GetFilesByCourseCommand, PaginatedCourseFilesDto> commandHandler,
            CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                    new GetFilesByCourseCommand(id, new Pagination(page, pageSize)),
                    token);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("your")]
        public async Task<IActionResult> GetAuthorsCoursesAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromServices] ICommandHandler<GetAuthorsCoursesCommand, PaginatedCourcesDto> commandHandler,
            CancellationToken token)
        {
            Pagination pagination = new Pagination(
                page,
                pageSize
            );

            var courses = await commandHandler.HandleAsync(
                new GetAuthorsCoursesCommand(pagination),
                token
            );

            return Ok(courses);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("{courseId}/coauthors/add")]
        public async Task<IActionResult> AddCoauthorAsync(
                [FromServices] ICommandHandler<AddCoauthorCommand> commandHandler,
                [FromRoute] Guid courseId,
                [FromBody] Guid userId,
                CancellationToken token
            )
        {
            AddCoauthorCommand command = new AddCoauthorCommand(
                    courseId,
                    userId
                );

            await commandHandler.HandleAsync(command, token);

            return Ok();
        }
    }
}
