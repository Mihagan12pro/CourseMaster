using CourseMaster.Shared;

namespace CourseMaster.Application.Files.Handlers.GetAdderFiles
{
    public record GetAdderFilesCommand(
        Pagination Pagination) 
    : ICommand;
}
