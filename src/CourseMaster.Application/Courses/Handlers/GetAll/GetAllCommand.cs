using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Handlers.GetAll
{
    public record GetAllCommand(Pagination Pagination) : ICommand;
}
