using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.GetAuthorsCourses
{
    internal class GetAuthorsCoursesCommandHandler 
        : ICommandHandler<GetAuthorsCoursesCommand, PaginatedCourcesDto>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly ICoursesRepository _coursesRepository;

        public async Task<PaginatedCourcesDto> HandleAsync(
            GetAuthorsCoursesCommand command,
            CancellationToken token)
        {
            Guid authorId = _httpContext.GetUserId();

            var courses = await _coursesRepository.GetAuthorCoursesAsync(
                authorId,
                command.Pagination.PageSize,
                command.Pagination.Skip,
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

        public GetAuthorsCoursesCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository coursesRepository)
        {
            _httpContext = httpContext;
            _coursesRepository = coursesRepository;
        }
    }
}
