using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Files.Contracts
{
    public record NewCourseFileDto(
        Guid AdderId,
        Guid CourseId, 
        CourseFileStatus Status,
        string FileName,
        string Path
    );
}
