namespace CourseMaster.Application.Files.Handlers.ModerateFile
{
    public record ModerateFileCommand(
        Guid Id, 
        bool IsAccepted
    ) : ICommand;
}
