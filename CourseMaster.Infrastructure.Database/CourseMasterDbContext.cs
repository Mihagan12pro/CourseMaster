using CourseMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database
{
    public class CourseMasterDbContext : DbContext
    {
        public DbSet<Tag> Tags { get; set; }

        public DbSet<Course> Cources { get; set; }

        public CourseMasterDbContext(DbContextOptions<CourseMasterDbContext> options)
            : base(options)
        {
                    
        }
    }
}
