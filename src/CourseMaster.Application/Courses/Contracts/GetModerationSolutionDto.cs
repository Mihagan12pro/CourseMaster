namespace CourseMaster.Application.Courses.Contracts
{
    public record GetModerationSolutionDto(
        Guid Id,
        DateTime DateTime,
        bool IsAccepted,
        string? Comment
    );
}
