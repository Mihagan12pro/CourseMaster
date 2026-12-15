using CourseMaster.Application.Auth;
using CourseMaster.Application.Auth.Contracts;
using CourseMaster.Domain.Entities.Human;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Users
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

        public async Task<IEnumerable<User>> GetUsersAsync(
            int count,
            int offset,
            CancellationToken token)
        {
            var users = await _dbContext.Users
                .Skip(offset)
                .Take(count)
                .ToListAsync(token);

            return users;
        }

        public UsersRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
