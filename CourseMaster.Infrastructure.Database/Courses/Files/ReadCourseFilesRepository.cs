using CourseMaster.Application.Files.Reppositories;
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
                .Where(cf => cf.Status == CourseFileStatus.SendedForModeration ||
                        cf.Status == CourseFileStatus.AcceptedByAdmin);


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
            var courses = _dbContext.CoursesFiles.Where(cf => cf.CourseId == courseId);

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
                .Where(cf => cf.Status == CourseFileStatus.AcceptedByAdmin);


            return await courses.Skip(offset)
                                .Take(count)
                                .ToListAsync();
        }

        public async Task<CourseFile> GetFileByIdAsync(
            Guid id,
            CancellationToken token)
                => await _dbContext.CoursesFiles.FirstAsync(cf => cf.Id == id, token);

        public ReadCourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;                
        }
    }
}
