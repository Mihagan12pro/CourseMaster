using CourseMaster.Application.Courses;
using CourseMaster.Domain.Entities;
using CourseMaster.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Infrastructure.Database.Courses
{
    internal class CoursesRepository : ICoursesRepository
    {
        private readonly CourseMasterDbContext _dbContext;

        public async Task<Guid> AddAsync(CancellationToken token)
        {
            Course course = new Course
            {
                Status = CourseStatus.Created
            };

            await _dbContext.Cources.AddAsync(course, token);
            await _dbContext.SaveChangesAsync(token);


            return course.Id;
        }

        public CoursesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
