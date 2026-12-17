namespace CourseMaster.Application.Courses.Handlers.Send
{
    public record SendCourseCommand(Guid Id) : ICommand;
}
