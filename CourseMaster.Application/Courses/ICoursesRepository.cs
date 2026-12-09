namespace CourseMaster.Application.Courses
{
    public interface ICoursesRepository
    {
        Task<Guid> AddAsync(CancellationToken token);
    }
}
