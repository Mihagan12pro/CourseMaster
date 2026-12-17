using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Users.Contracts
{
    public record GetUserDto(
        Guid id,
        string Login,
        Roles Role,
        bool AreYou
    );
}
