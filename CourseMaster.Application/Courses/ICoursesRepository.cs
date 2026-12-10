using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Domain.Entities;
using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses
{
    public interface ICoursesRepository
    {
        Task<Guid> AddAsync(CancellationToken token);

        Task<Course> GetByIdAsync(
            Guid id, 
            CancellationToken token
        );

        Task EditCourseCard(
            Guid id, 
            string Title, 
            string Description,
            CancellationToken token
        );

        Task ChangeCourseStatusAsync(
            Guid id,
            CourseStatus status,
            CancellationToken token
        );

        Task<IEnumerable<Course>> GetCoursesAsync(
            int count,
            int offset,
            CancellationToken token
        );

        Task ModerateAsync(
            ModerateCommand command,
            CancellationToken token);
    }
}
