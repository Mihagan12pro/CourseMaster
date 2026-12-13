using CourseMaster.Application.Auth.Contracts;

namespace CourseMaster.Application.Auth
{
    public interface IUsersRepository
    {
        Task<bool> CheckUserExistenceAsync(
            LoginDto login, 
            CancellationToken token);
    }
}
