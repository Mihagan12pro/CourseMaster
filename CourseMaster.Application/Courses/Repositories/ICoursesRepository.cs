using CourseMaster.Domain.Entities.Education;
using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Repositories
{
    public interface ICoursesRepository
    {
        Task<Guid> AddAsync(
            Guid userId,
            CancellationToken token
        );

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

        Task<IEnumerable<Course>> GetCoursesAsync(
            int count,
            int offset,
            Filters<Course> filters,
            CancellationToken token
        );

        Task<IEnumerable<Course>> GetAuthorCoursesAsync(
            Guid authorId,
            int count,
            int offset,
            CancellationToken token
        );

        Task ResubmitCourseAsync(
            Guid id,
            CancellationToken token);

        Task<bool> CheckCourseHasCoauthorAsync(
            Guid authorId,
            Guid courseId,
            CancellationToken token);

        Task AddCoauthorAsync(
            Guid courseId,
            Guid userId, 
            CancellationToken token);
    }
}
