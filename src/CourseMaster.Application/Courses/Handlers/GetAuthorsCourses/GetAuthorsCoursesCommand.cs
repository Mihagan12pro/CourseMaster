using CourseMaster.Shared;

namespace CourseMaster.Application.Courses.Handlers.GetAuthorsCourses
{
    public record GetAuthorsCoursesCommand(Pagination Pagination) : ICommand;
}
