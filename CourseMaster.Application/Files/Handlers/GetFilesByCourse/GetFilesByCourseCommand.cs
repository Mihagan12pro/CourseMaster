using CourseMaster.Shared;

namespace CourseMaster.Application.Files.Handlers.GetFilesByCourse
{
    public record GetFilesByCourseCommand(
        Guid CourseId, 
        Pagination Pagination
    ) : ICommand;
}
