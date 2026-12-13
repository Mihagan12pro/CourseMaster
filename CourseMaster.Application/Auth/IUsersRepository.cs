using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Domain.Entities;

namespace CourseMaster.Application.Auth
{
    public interface IUsersRepository
    {
        Task<User> GetUserAsync(
            LoginDto login, 
            CancellationToken token);
    }
}
