using CourseMaster.Domain.Entities;

namespace CourseMaster.Application.Courses
{
    public interface ICoursesRepository
    {
        Task<Guid> AddAsync(CancellationToken token);

        Task<Course> GetByIdAsync(Guid id, CancellationToken token);

        Task EditCourseCard(
            Guid id, 
            string Title, 
            string Description,
            CancellationToken token
        );
    }
}
