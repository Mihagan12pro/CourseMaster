using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Contracts
{
    public record NewCourseFileDto(
        Guid AdderId,
        Guid CourseId, 
        CourseFileStatus Status,
        string FileName,
        string Path
    );
}
