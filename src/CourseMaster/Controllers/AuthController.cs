using CourseMaster.Application;
using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Application.Auth.Handlers.Login;
using Microsoft.AspNetCore.Mvc;

namespace CourseMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(
            [FromServices]ICommandHandler<LoginCommand, string> commandHandler,
            [FromBody] LoginDto loginDto,
            CancellationToken token)
        {
            var result = await commandHandler.HandleAsync(
                new LoginCommand(
                    loginDto.Login, 
                    loginDto.Password),
                token
            );

            return Ok(result);
        }
    }
}
