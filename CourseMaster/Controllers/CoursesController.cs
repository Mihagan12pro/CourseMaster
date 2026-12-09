using CourseMaster.Application;
using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Handlers.Create;
using CourseMaster.Application.Courses.Handlers.EditCard;
using CourseMaster.Application.Courses.Handlers.GetCard;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateAsync(
            [FromServices] ICommandHandler<CreateCourseCommand, Guid> commandHandler, 
            CancellationToken token)
        {
            Guid id = await commandHandler.HandleAsync(new CreateCourseCommand(), token);

            return Created($"{Request.Path}/{id}", id);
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
    }
}
