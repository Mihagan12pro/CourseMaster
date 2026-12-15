using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Entities.Human;
using CourseMaster.Domain.Enums;
using CourseMaster.Domain.Pivots;
using CourseMaster.Shared;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Courses
{
    internal class CoursesRepository : ICoursesRepository
    {
        private readonly CourseMasterDbContext _dbContext;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public async Task<Guid> AddAsync(Guid userId, CancellationToken token)
        {
            User author = await _dbContext.Users.FirstAsync(
                u => u.Id == userId, 
                token
            );

            Course course = new Course
            {
                Id = Guid.NewGuid(),
                Status = CourseStatus.Draft
            };

            CourseAuthor courseAuthor = new CourseAuthor
            {
                AuthorId = author.Id,
                CourseId = course.Id
            };

            await _dbContext.Courses.AddAsync(course, token);
            await _dbContext.CourseAuthors.AddAsync(courseAuthor, token);

            await _dbContext.SaveChangesAsync(token);

            return course.Id;
        }

        public async Task<Course> GetByIdAsync(
            Guid id,
            CancellationToken token)
                => await _dbContext.Courses.FirstAsync(c => c.Id == id, token);

        public async Task EditCourseCard(
            Guid id,
            string Title, 
            string Description,
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == id, token);

            course.Title = Title;
            course.Description = Description;

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<IEnumerable<Course>> GetCoursesAsync(
            int count,
            int offset,
            Filters<Course> filters,
            CancellationToken token)
                => await filters.ApplyFilters(_dbContext.Courses)
                    .Skip(offset)
                    .Take(count)
                    .ToListAsync(token);

        public async Task ResubmitCourseAsync(
            Guid id, 
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == id && c.Status == CourseStatus.Rejected, token);

            course.Status = CourseStatus.Draft;

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<bool> CheckCourseHasCoauthorAsync(
            Guid authorId, 
            Guid courseId, 
            CancellationToken token)
        {
            var author = await _dbContext.CourseAuthors.FirstOrDefaultAsync(
                ca => ca.CourseId == courseId &&
                    ca.AuthorId == authorId
            );

            return author != null;
        }

        public async Task<IEnumerable<Course>> GetAuthorCoursesAsync(
            Guid authorId,
            int count,
            int offset,
            CancellationToken token)
                => await _dbContext.Courses
                    .Join(_dbContext.CourseAuthors,
                        c => c.Id,
                        ca => ca.CourseId,
                        (c, ca) => new { c, ca })
                    .Where(x => x.ca.AuthorId == authorId)
                    .Select(x => x.c)
                    .Skip(offset)
                    .Take(count)
                    .ToListAsync(token);

        public async Task AddCoauthorAsync(
            Guid courseId, 
            Guid userId,
            CancellationToken token)
        {
            await _dbContext.CourseAuthors.AddAsync(
                new CourseAuthor
                {
                     AuthorId = userId,
                     CourseId = courseId,
                },
                token
            );

            await _dbContext.SaveChangesAsync(token);
        }

        public CoursesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
