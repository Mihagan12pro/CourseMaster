using CourseMaster.Application.Courses;
using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Domain.Entities;
using CourseMaster.Domain.Enums;
using CourseMaster.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace CourseMaster.Infrastructure.Database.Courses
{
    internal class CoursesRepository : ICoursesRepository
    {
        private readonly CourseMasterDbContext _dbContext;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public async Task<Guid> AddAsync(CancellationToken token)
        {
            Course course = new Course
            {
                Status = CourseStatus.Created
            };

            await _dbContext.Courses.AddAsync(course, token);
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

        public async Task ChangeCourseStatusAsync(
            Guid id, 
            CourseStatus status,
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(
                c => c.Id == id, token);


            try
            {
                await _semaphore.WaitAsync();

                course.Status = status;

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

        public async Task<IEnumerable<Course>> GetCoursesAsync(
            int count,
            int offset,
            CancellationToken token)
        {
            var courses = _dbContext.Courses
                .Skip(offset)
                .Take(count)
                .ToList();

            return courses;
        }

        public async Task ModerateAsync(
            ModerateCommand command,
            CancellationToken token)
        {
            Course course = await _dbContext.Courses.FirstAsync(c => c.Id == command.Id);
            if (course.Status == CourseStatus.Moderating)
            {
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
        }

        public CoursesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
