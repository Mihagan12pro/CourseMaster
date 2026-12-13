using CourseMaster.Application.Auth;
using CourseMaster.Application.Auth.Contracts;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Auth
{
    internal class UsersRepository : IUsersRepository
    {
        private readonly CourseMasterDbContext _dbContext;

        public async Task<bool> CheckUserExistenceAsync(
            LoginDto login,
            CancellationToken token)
                => await _dbContext.Users.FirstOrDefaultAsync(
                    u => u.Login == login.Login &&
                        u.HashedPassword == login.Password, token)
                            != null;

        public UsersRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
