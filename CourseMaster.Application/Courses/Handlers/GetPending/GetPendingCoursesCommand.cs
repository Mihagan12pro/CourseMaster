using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Handlers.GetPending
{
    public record GetPendingCoursesCommand(Pagination Pagination) : ICommand;
}
