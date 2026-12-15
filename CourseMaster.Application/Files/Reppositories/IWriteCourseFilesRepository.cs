using CourseMaster.Application.Files.Contracts;
using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Files.Reppositories
{
    public interface IWriteCourseFilesRepository
    {
        Task<Guid> AddAsync(
            NewCourseFileDto newCourseFile,
            CancellationToken token
        );

        Task ModerateFileAsync(
            Guid fileId,
            bool isAccepted,
            CancellationToken token
        );

        Task ChangeFilesStatusAsync(
            Guid courseId, 
            CourseFileStatus oldStatus,
            CourseFileStatus newStatus,
            CancellationToken token
        );

        Task SendFileForModeration(
            Guid fileId,
            CancellationToken token);
    }
}
