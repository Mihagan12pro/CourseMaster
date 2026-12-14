using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Contracts
{
    public record NewCourseFileDto(
        Guid AdderId,
        Guid CourseId, 
        string FileName,
        string Path
    );
}
