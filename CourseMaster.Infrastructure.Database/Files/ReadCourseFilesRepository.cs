using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Files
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
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == courseId, token
           );

            var courses = _dbContext.CoursesFiles
                .Where(cf => cf.Status == CourseFileStatus.SentForModeration ||
                        cf.Status == CourseFileStatus.AcceptedByAdmin
                        && cf.CourseId == course.Id);


            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync(token);
        }

        public async Task<IEnumerable<CourseFile>> GetCourseFilesForAuthorAsync(
            Guid courseId, 
            int count, 
            int offset, 
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == courseId, token
            );

            var courses = _dbContext.CoursesFiles.Where(cf => cf.CourseId == course.Id);

            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync(token);
        }

        public async Task<IEnumerable<CourseFile>> GetCourseFilesAsync(
            Guid courseId,
            int count,
            int offset,
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == courseId, token
            );

            var files = _dbContext.CoursesFiles
                .Where(cf => cf.Status == CourseFileStatus.AcceptedByAdmin
                && cf.CourseId == course.Id
            );


            return await files.Skip(offset)
                                .Take(count)
                                .ToListAsync(token);
        }

        public async Task<CourseFile> GetFileByIdAsync(
            Guid id,
            CancellationToken token)
                => await _dbContext.CoursesFiles.FirstAsync(cf => cf.Id == id, token);

        public async Task<IEnumerable<CourseFile>> GetFilesByAdderAsync(
            Guid adderId, 
            int count, 
            int offset,
            CancellationToken token)
        {
            var files = _dbContext.CoursesFiles.Where(
                f => f.AdderId == adderId);

            return await files.Skip(offset)
                                .Take(count)
                                .ToListAsync();
        }

        public ReadCourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;                
        }
    }
}
