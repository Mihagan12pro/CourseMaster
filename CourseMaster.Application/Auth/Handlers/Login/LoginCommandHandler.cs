using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Auth.Handlers.Login
{
    internal class LoginCommandHandler : ICommandHandler<LoginCommand, string>
    {
        private readonly IUsersRepository _repository;
        private readonly ISecurityService _securityService;

        public async Task<string> HandleAsync(
            LoginCommand command, 
            CancellationToken token)
        {
            LoginDto login = new LoginDto(
                command.Login,
                _securityService.HashSha256(command.Password)//Temporary solutions
            );

            if (!await _repository.CheckUserExistenceAsync(login, token))
                throw new Exception("Invalid login or password!");//Temporary solution

            return string.Empty;
        }

        public LoginCommandHandler(
            ISecurityService securityService,
            IUsersRepository repository)
        {
            _securityService = securityService;
            _repository = repository;
        }
    }
}
