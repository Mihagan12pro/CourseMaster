using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Files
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

        public async Task ChangeFilesStatusAsync(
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

        public async Task ModerateFileAsync(
            Guid fileId,
            bool isAccepted,
            CancellationToken token)
        {
            var file = await _dbContext.CoursesFiles.FirstAsync(
                f => f.Id == fileId,
                token);

            if (isAccepted)
                file.Status = CourseFileStatus.AcceptedByAdmin;
            else
                file.Status = CourseFileStatus.RejectedByAdmin;

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task SendFileForModeration(
            Guid fileId,
            CancellationToken token)
        {
            var file = await _dbContext.CoursesFiles.FirstAsync(f => f.Id == fileId);
            file.Status = CourseFileStatus.SentForModeration;

            await _dbContext.SaveChangesAsync(token);
        }

        public WriteCourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
