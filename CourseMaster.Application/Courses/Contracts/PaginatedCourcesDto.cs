namespace CourseMaster.Application.Courses.Contracts
{
    public record PaginatedCourcesDto(
        int Count,
        int Page,
        int PageSize,
        IEnumerable<GetCourseCardDto> Courses
    );
}
