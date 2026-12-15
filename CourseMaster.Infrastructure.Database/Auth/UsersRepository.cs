using CourseMaster.Application.Auth;
using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Domain.Entities.Human;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Auth
{
    internal class UsersRepository : IUsersRepository
    {
        private readonly CourseMasterDbContext _dbContext;

        public async Task<User> GetUserAsync(
            LoginDto login,
            CancellationToken token)
                => await _dbContext.Users.FirstOrDefaultAsync(
                    u => u.Login == login.Login &&
                        u.HashedPassword == login.Password, token);

        public async Task<User> GetUserAsync(
            Guid id, 
            CancellationToken token)
                => await _dbContext.Users.FirstOrDefaultAsync(
                       u => u.Id == id, 
                       token
                   );

        public UsersRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
