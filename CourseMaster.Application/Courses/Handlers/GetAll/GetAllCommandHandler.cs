using CourseMaster.Application.Courses.Contracts;

namespace CourseMaster.Application.Courses.Handlers.GetAll
{
    internal class GetAllCommandHandler : ICommandHandler<GetAllCommand, PaginatedCourcesDto>
    {
        private readonly ICoursesRepository _coursesRepository;

        public async Task<PaginatedCourcesDto> HandleAsync(
            GetAllCommand command, 
            CancellationToken token)
        {
            var courses = await _coursesRepository.GetCoursesAsync(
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

        public GetAllCommandHandler(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }
    }
}
