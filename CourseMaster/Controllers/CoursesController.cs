using CourseMaster.Application;
using CourseMaster.Application.Courses.Handlers.Create;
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
            return Created();
        }

        
    }
}
