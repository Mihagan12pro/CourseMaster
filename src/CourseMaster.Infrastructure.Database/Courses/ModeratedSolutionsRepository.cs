using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using CourseMaster.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Courses
{
    internal class ModeratedSolutionsRepository
        : IModeratedSolutionsRepository
    {
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private readonly CourseMasterDbContext _dbContext;

        public async Task<ModerationSolution> GetLastAsync(
            Guid courseId,
            CancellationToken token)
                => await _dbContext.ModerationSolutions
                    .OrderBy(ms => ms.DateTime)
                        .LastAsync(ms => ms.CourseId == courseId);

        public async Task ModerateAsync(
            ModerateCommand command,
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == command.Id &&
                c.Status == CourseStatus.Pending);
            try
            {
                await _semaphore.WaitAsync();

                await _dbContext.ModerationSolutions.AddAsync(
                        new ModerationSolution
                        {
                            CourseId = course.Id,

                            DateTime = DateTime.UtcNow,

                            IsAccepted = command.IsAccepted,

                            Comment = command.Comment
                        }
                    );

                if (command.IsAccepted)
                {
                    course.Status = CourseStatus.Published;
                }
                else
                {
                    course.Status = CourseStatus.Rejected;
                }

                await _dbContext.SaveChangesAsync(token);
            }
            catch
            {
                throw;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task SendForModerationAsync(
            Guid id,
            CancellationToken token)
        {
            var course = await _dbContext.Courses.FirstAsync(
                c => c.Id == id && c.Status == CourseStatus.Draft);

            course.Status = CourseStatus.Pending;
            await _dbContext.SaveChangesAsync(token);
        }

        public ModeratedSolutionsRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
