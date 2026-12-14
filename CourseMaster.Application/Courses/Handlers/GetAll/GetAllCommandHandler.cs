using CourseMaster.Application.Auth;
using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Extensions;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Entities.Human;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.GetAll
{
    internal class GetAllCommandHandler : ICommandHandler<GetAllCommand, PaginatedCourcesDto>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IUsersRepository _usersRepository;
        private readonly ICoursesRepository _coursesRepository;

        public async Task<PaginatedCourcesDto> HandleAsync(
            GetAllCommand command, 
            CancellationToken token)
        {
            Filters<Course> filters = new Filters<Course>();
            User user = await _usersRepository.GetUserAsync(
                _httpContext.GetUserId(),
                token
            );

            if (user.Role == Roles.Admin)
            {
                filters.Add(
                    (c => c.Status == CourseStatus.Moderating ||
                        c.Status == CourseStatus.Published)
                );
            }
            else
            {
                filters.Add( c =>
                        c.Status == CourseStatus.Published
                );
            }


            var courses = await _coursesRepository.GetCoursesAsync(
                command.Pagination.PageSize, 
                command.Pagination.Skip,
                filters,
                token
            );

            return new PaginatedCourcesDto(
                courses.Count(),
                command.Pagination.Page,
                command.Pagination.PageSize,
                courses.Select(c => new GetCourseCardDto(
                    c.Id,
                    c.Title, 
                    c.Description, 
                    c.Status)
                )
            );
        }

        public GetAllCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository coursesRepository,
            IUsersRepository usersRepository)
        {
            _httpContext = httpContext;

            _usersRepository = usersRepository;
            _coursesRepository = coursesRepository;
        }
    }
}
