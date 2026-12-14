using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Entities.Human;
using CourseMaster.Domain.Pivots;
using CourseMaster.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database
{
    public class CourseMasterDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseFile> CoursesFiles { get; set; }

        public DbSet<CourseAuthor> CourseAuthors { get; set; }

        public DbSet<ModerationSolution> ModerationSolutions { get; set; }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Salt> Salts { get; set; }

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

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Login)
                .IsUnique();
            modelBuilder.Entity<User>()
               .Property(p => p.Role)
               .HasConversion<string>();
            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithMany(e => e.Users)
                .HasForeignKey(e => e.EmployeeId);

            modelBuilder.Entity<CourseAuthor>()
                .HasKey(ca => new { ca.AuthorId, ca.CourseId });
            modelBuilder.Entity<CourseAuthor>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(ca => ca.AuthorId);

            modelBuilder.Entity<CourseAuthor>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(ca => ca.CourseId);

            modelBuilder.Entity<CourseFile>()
                .HasOne(cf => cf.Course)
                .WithMany(c => c.CourseFiles)
                .HasForeignKey(cf => cf.CourseId);
            modelBuilder.Entity<CourseFile>()
                .HasOne(cf => cf.Adder)
                .WithMany(c => c.Files)
                .HasForeignKey(cf => cf.AdderId);
            modelBuilder.Entity<CourseFile>()
                .Property(p => p.Status)
                .HasConversion<string>();
        }

        public CourseMasterDbContext(DbContextOptions<CourseMasterDbContext> options)
            : base(options)
        {
                    
        }
    }
}
