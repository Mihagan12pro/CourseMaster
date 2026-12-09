namespace CourseMaster.Application.Courses.Handlers.EditCard
{
    public record EditCardCommand(
        Guid Id,
        string Titie,
        string Description) : ICommand;
}
