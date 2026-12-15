namespace CourseMaster.Application.Files.Handlers.SendForModeration
{
    public record SendFileForModerationCommand(Guid Id) : ICommand;
}
