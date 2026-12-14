using CourseMaster.Application.Courses.Repositories.Files;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Courses.Files
{
    internal class ReadCourseFilesRepository 
        : IReadCourseFilesRepository
    {
        private readonly CourseMasterDbContext _dbContext;

        public async Task<IEnumerable<CourseFile>> GetCourseFilesForAdminAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token)
        {
            var courses = _dbContext.CoursesFiles
                .Join(
                    _dbContext.Courses,
                    f => f.Id,
                    c => c.Id,
                    (f, c) => new {f, c}
                ).Where(
                    i => i.c.Status == CourseStatus.Pending || 
                        i.c.Status == CourseStatus.Published
                        ).Select(fc => fc.f);


            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync();
        }

        public async Task<IEnumerable<CourseFile>> GetCourseFilesForAuthorAsync(
            Guid courseId, 
            int count, 
            int offset, 
            CancellationToken token)
        {
            var courses = _dbContext.CoursesFiles
                .Join(
                    _dbContext.Courses,
                    f => f.Id,
                    c => c.Id,
                    (f, c) => new { f, c }
                )
                .Select(fc => fc.f);

            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync();
        }

        public async Task<IEnumerable<CourseFile>> GetCourseFilesAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token)
        {
            var courses = _dbContext.CoursesFiles
               .Join(
                   _dbContext.Courses,
                   f => f.Id,
                   c => c.Id,
                   (f, c) => new { f, c }
               ).Where(
                   i => i.c.Status == CourseStatus.Published
                       )
               .Select(fc => fc.f);


            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync();
        }

        public ReadCourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;                
        }
    }
}
