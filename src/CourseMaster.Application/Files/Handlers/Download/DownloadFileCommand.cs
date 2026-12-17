namespace CourseMaster.Application.Files.Handlers.Download
{
    public record DownloadFileCommand(Guid Id) : ICommand;
}
