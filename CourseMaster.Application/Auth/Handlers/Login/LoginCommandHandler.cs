using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Application.Services;
using CourseMaster.Shared.Exceptions.Client;

namespace CourseMaster.Application.Auth.Handlers.Login
{
    internal class LoginCommandHandler : ICommandHandler<LoginCommand, string>
    {
        private readonly IUsersRepository _repository;
        private readonly ISecurityService _securityService;
        private readonly IJwtService _jwtService;

        public async Task<string> HandleAsync(
            LoginCommand command, 
            CancellationToken token)
        {
            LoginDto login = new LoginDto(
                command.Login,
                _securityService.HashSha256(command.Password)//Temporary solutions
            );

            var user = await _repository.GetUserAsync(login, token);

            if (user == null)
                throw new BadRequestException("Invalid login or password!");

            CreateSymmetricTokenDto createSymmetric = new CreateSymmetricTokenDto(
                user.Id,
                user.Login,
                user.Role
            );

            return _jwtService.CreateJwtSymmetric(createSymmetric);
        }

        public LoginCommandHandler(
            ISecurityService securityService,
            IJwtService jwtService,
            IUsersRepository repository)
        {
            _securityService = securityService;
            _jwtService = jwtService;

            _repository = repository;
        }
    }
}
