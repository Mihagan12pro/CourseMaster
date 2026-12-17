using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Contracts
{
    public record GetCourseCardDto(
        Guid Id,
        string Title,
        string Description,
        CourseStatus Status);
}
