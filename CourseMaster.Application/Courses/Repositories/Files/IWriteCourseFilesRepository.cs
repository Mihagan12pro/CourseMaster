using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Repositories.Files
{
    public interface IWriteCourseFilesRepository
    {
        Task<Guid> AddAsync(
            NewCourseFileDto newCourseFile,
            CancellationToken token
        );

        Task ChangeStatusAsync(
            Guid courseId, 
            CourseFileStatus oldStatus,
            CourseFileStatus newStatus,
            CancellationToken token);
    }
}
