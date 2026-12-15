namespace CourseMaster.Application.Files.Handlers.AddFile
{
    public record AddFileCommand(
        Guid CourseId,
        string Path,
        string FileName
    ) : ICommand;
}
