using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories.Files;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Courses.Files
{
    internal class WriteCourseFilesRepository : IWriteCourseFilesRepository
    {
        private readonly CourseMasterDbContext _dbContext;

        public async Task<Guid> AddAsync(
            NewCourseFileDto newCourseFile, 
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == newCourseFile.CourseId,
                token
            );

            CourseFile courseFile = new CourseFile
            {
                CourseId = course.Id,

                AdderId = newCourseFile.AdderId,

                Name = newCourseFile.FileName,

                Path = newCourseFile.Path,

                Status = newCourseFile.Status
            };

            await _dbContext.CoursesFiles.AddAsync(courseFile, token);
            await _dbContext.SaveChangesAsync(token);

            return courseFile.Id;
        }

        public async Task ChangeStatusAsync(
            Guid courseId,
            CourseFileStatus oldStatus,
            CourseFileStatus newStatus,
            CancellationToken token)
        {
            var courses = _dbContext.CoursesFiles
                .Where(cf => cf.CourseId == courseId && cf.Status == oldStatus);
            foreach(var course in courses )
                course.Status = newStatus;

            await _dbContext.SaveChangesAsync(token);
        }

        public WriteCourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
