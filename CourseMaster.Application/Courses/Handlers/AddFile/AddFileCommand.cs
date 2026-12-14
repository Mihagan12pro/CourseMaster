namespace CourseMaster.Application.Courses.Handlers.AddFile
{
    public record AddFileCommand(
        Guid CourseId,
        string Path,
        string FileName
    ) : ICommand;
}
