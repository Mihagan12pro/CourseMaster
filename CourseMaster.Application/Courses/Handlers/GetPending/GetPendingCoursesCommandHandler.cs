using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Handlers.GetPending
{
    internal class GetPendingCoursesCommandHandler
        : ICommandHandler<GetPendingCoursesCommand, PaginatedCourcesDto>
    {
        private readonly ICoursesRepository _coursesRepository;

        public async Task<PaginatedCourcesDto> HandleAsync(
            GetPendingCoursesCommand command, 
            CancellationToken token)
        {
            var courses = await _coursesRepository.GetCoursesAsync(
                command.Pagination.PageSize,
                command.Pagination.Skip,
                new Filters<Course> { (c) => c.Status == CourseStatus.Pending },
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

        public GetPendingCoursesCommandHandler(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }
    }
}
