using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Domain.Entities.Education;

namespace CourseMaster.Application.Courses.Handlers.GetCard
{
    internal class GetCourseCardCommandHandler : ICommandHandler<GetCourseCardCommand, GetCourseCardDto>
    {
        private readonly ICoursesRepository _coursesRepository;

        public async Task<GetCourseCardDto> HandleAsync(
            GetCourseCardCommand command, 
            CancellationToken token)
        {
            Course course = await _coursesRepository.GetByIdAsync(
                command.Id,
                token
            );

            return new GetCourseCardDto(
                course.Id, 
                course.Title,
                course.Description,
                course.Status
            );
        }

        public GetCourseCardCommandHandler(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }
    }
}
