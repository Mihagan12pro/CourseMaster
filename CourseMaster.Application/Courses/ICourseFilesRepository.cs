using CourseMaster.Application.Courses.Contracts;

namespace CourseMaster.Application.Courses
{
    public interface ICourseFilesRepository
    {
        Task<Guid> AddAsync(
            NewCourseFileDto newCourseFile,
            CancellationToken token
        );
    }
}
