namespace CourseMaster.Application.Courses.Handlers.Moderate
{
    public record ModerateCommand(
        Guid Id, 
        bool IsAccepted,
        string? Comment) : ICommand;
}
