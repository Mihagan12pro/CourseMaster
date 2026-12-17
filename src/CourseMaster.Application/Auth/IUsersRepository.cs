using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Domain.Entities.Human;

namespace CourseMaster.Application.Auth
{
    public interface IUsersRepository
    {
        Task<User> GetUserAsync(
            Guid id,
            CancellationToken token
        );

        Task<User> GetUserAsync(
            LoginDto login, 
            CancellationToken token
        );

        Task<IEnumerable<User>> GetUsersAsync(
            int count,
            int offset,
            CancellationToken token);
    }
}
