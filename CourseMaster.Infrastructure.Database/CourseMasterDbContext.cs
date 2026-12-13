using CourseMaster.Domain.Entities;
using CourseMaster.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database
{
    public class CourseMasterDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        public DbSet<ModerationSolution> ModerationSolutions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<ModerationSolution>()
                .HasOne(ms => ms.Course)
                .WithMany(c => c.ModerationSolutions)
                .HasForeignKey(c => c.CourseId);
        }

        public CourseMasterDbContext(DbContextOptions<CourseMasterDbContext> options)
            : base(options)
        {
                    
        }
    }
}
