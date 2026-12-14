using CourseMaster.Application.Courses;
using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster.Infrastructure.Database.Courses
{
    internal class CourseFilesRepository : ICourseFilesRepository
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

                Status = CourseFileStatus.Draft
            };

            await _dbContext.CoursesFiles.AddAsync(courseFile, token);
            await _dbContext.SaveChangesAsync(token);

            return courseFile.Id;
        }

        public CourseFilesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
