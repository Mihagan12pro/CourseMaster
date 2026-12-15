using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Files.Reppositories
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
