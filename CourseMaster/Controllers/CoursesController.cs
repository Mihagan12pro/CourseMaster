using CourseMaster.Application;
using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Handlers.Create;
using CourseMaster.Application.Courses.Handlers.EditCard;
using CourseMaster.Application.Courses.Handlers.GetAll;
using CourseMaster.Application.Courses.Handlers.GetCard;
using CourseMaster.Application.Courses.Handlers.GetLastModerated;
using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Application.Courses.Handlers.Resubmit;
using CourseMaster.Application.Courses.Handlers.Send;
using CourseMaster.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(
            [FromServices] ICommandHandler<CreateCourseCommand, Guid> commandHandler, 
            CancellationToken token)
        {
            Guid id = await commandHandler.HandleAsync(new CreateCourseCommand(), token);

            return Created($"{Request.Path}/{id}", id);
        }

        [HttpGet("all")]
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

        [HttpPost("{id}/card/moderate")]
        public async Task<IActionResult> AcceptCardAsync(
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

        [HttpPost("moderated/{id}/resubmit")]
        public async Task<IActionResult> ResubmitCardAsync(
            [FromServices] ICommandHandler<ResubmitCommand> commandHandler,
            [FromRoute] Guid id,
            CancellationToken token)
        {
            await commandHandler.HandleAsync(new ResubmitCommand(id), token);

            return Ok();
        }
    }
}
