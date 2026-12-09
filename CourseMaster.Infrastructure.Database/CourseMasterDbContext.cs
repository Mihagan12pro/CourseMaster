using CourseMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database
{
    public class CourseMasterDbContext : DbContext
    {
        public DbSet<Tag> Tags { get; set; }

        public DbSet<Course> Cources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>()
                .Property(p => p.Status)
                .HasConversion<string>(); ;
        }

        public CourseMasterDbContext(DbContextOptions<CourseMasterDbContext> options)
            : base(options)
        {
                    
        }
    }
}
