namespace CourseMaster.Application.Users.Contracts
{
    public record PaginatedUsersDto(
        int Count,
        int Page,
        int PageSize,
        IEnumerable<GetUserDto> Courses
    );
}
