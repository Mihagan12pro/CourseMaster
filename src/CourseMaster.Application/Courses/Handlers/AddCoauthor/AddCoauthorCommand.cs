namespace CourseMaster.Application.Courses.Handlers.AddCoauthor
{
    public record AddCoauthorCommand(
        Guid CourseId,
        Guid UserId
    ) : ICommand;
}
