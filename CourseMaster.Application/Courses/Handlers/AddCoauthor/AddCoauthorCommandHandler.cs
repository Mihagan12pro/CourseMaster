using CourseMaster.Application.Auth;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Domain.Entities.Human;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.AddCoauthor
{
    internal class AddCoauthorCommandHandler : ICommandHandler<AddCoauthorCommand>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IUsersRepository _usersRepository;
        private readonly ICoursesRepository _coursesRepository;

        public async Task HandleAsync(
            AddCoauthorCommand command, 
            CancellationToken token)
        {
            if (!await _coursesRepository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.CourseId, token))
                throw new ForbidException("Only a course co-author can add new course co-authors!");

            User user = await _usersRepository.GetUserAsync(command.UserId, token);
            if (user == null)
                throw new NotFoundException($"The user with id = {command.UserId} does not exists!");
            else if (user.Role != Roles.Teacher)
                throw new BadRequestException("Only teachers can be coauthors of a course!");

            await _coursesRepository.AddCoauthorAsync(
                command.CourseId, 
                command.UserId,
                token
            );
        }

        public AddCoauthorCommandHandler(
            IHttpContextAccessor httpContext,
            IUsersRepository usersRepository,
            ICoursesRepository coursesRepository)
        {
            _httpContext = httpContext;

            _usersRepository = usersRepository;
            _coursesRepository = coursesRepository;
        }
    }
}
