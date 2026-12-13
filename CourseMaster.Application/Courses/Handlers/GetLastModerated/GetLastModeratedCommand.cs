namespace CourseMaster.Application.Courses.Handlers.GetLastModerated
{
    public record GetLastModeratedCommand(Guid Id) : ICommand;
}
