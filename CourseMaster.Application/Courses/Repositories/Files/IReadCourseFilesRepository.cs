using CourseMaster.Domain.Entities.Education;

namespace CourseMaster.Application.Courses.Repositories.Files
{
    public interface IReadCourseFilesRepository
    {
        Task<IEnumerable<CourseFile>> GetCourseFilesForAdminAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token
        );
        Task<IEnumerable<CourseFile>> GetCourseFilesForAuthorAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token
        );

        Task<IEnumerable<CourseFile>> GetCourseFilesAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token
        );
    }
}
