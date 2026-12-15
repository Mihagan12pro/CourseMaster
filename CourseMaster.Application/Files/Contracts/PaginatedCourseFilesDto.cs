namespace CourseMaster.Application.Files.Contracts
{
    public record PaginatedCourseFilesDto(
        int Count,
        int Page,
        int PageSize,
        IEnumerable<GetFileDto> Files
    );
}
