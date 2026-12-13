using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Auth.Contracts
{
    public record CreateSymmetricTokenDto(
        Guid UserId,
        string Login, 
        Roles Role
    );
}
