using CourseMaster.Application.Auth;
using CourseMaster.Application.Extensions;
using CourseMaster.Application.Users.Contracts;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Users.Handlers.GetAll
{
    internal class GetUsersCommandHandler : ICommandHandler<GetUsersCommand, PaginatedUsersDto>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IUsersRepository _usersRepository;

        public async Task<PaginatedUsersDto> HandleAsync(
            GetUsersCommand command,
            CancellationToken token)
        {
            var users = await _usersRepository.GetUsersAsync(
                command.Pagination.PageSize, 
                command.Pagination.Skip,
                token
            );

            Guid userId = _httpContext.GetUserId();

            return new PaginatedUsersDto(
                users.Count(),
                command.Pagination.Page,
                command.Pagination.PageSize,
                users.Select(u => new GetUserDto(
                      u.Id,
                      u.Login,
                      u.Role,
                      userId == u.Id
                      )
                ));
        }

        public GetUsersCommandHandler(
            IHttpContextAccessor httpContext,
            IUsersRepository usersRepository)
        {
            _httpContext = httpContext;

            _usersRepository = usersRepository;
        }
    }
}
