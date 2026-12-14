using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Handlers.GetFilesByCourse
{
    public record GetFilesByCourseCommand(
        Guid CourseId, 
        Pagination Pagination
    ) : ICommand;
}
