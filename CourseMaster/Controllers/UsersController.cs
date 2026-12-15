using CourseMaster.Application;
using CourseMaster.Application.Users.Contracts;
using CourseMaster.Application.Users.Handlers.GetAll;
using CourseMaster.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsersAsync(
            [FromServices]ICommandHandler<GetUsersCommand, PaginatedUsersDto> commandHandler,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            CancellationToken token
            )
        {
            var users = await commandHandler.HandleAsync(
                new GetUsersCommand(
                    new Pagination(page, pageSize)
                    ),
                token);

            return Ok(users);
        }
    }
}
