using CourseMaster.Application.Courses.Contracts;

namespace CourseMaster.Application.Courses.Repositories.Files
{
    public interface IWriteCourseFilesRepository
    {
        Task<Guid> AddAsync(
            NewCourseFileDto newCourseFile,
            CancellationToken token
        );
    }
}
