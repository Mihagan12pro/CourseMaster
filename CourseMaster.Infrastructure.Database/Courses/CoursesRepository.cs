using CourseMaster.Application.Courses;
using CourseMaster.Domain.Entities;
using CourseMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;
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

        public async Task<Course> GetByIdAsync(
            Guid id,
            CancellationToken token)
                => await _dbContext.Cources.FirstAsync(c => c.Id == id, token);

        public async Task EditCourseCard(
            Guid id,
            string Title, 
            string Description,
            CancellationToken token)
        {
            Course course = await _dbContext.Cources.FirstAsync(
                c => c.Id == id, token);

            course.Title = Title;
            course.Description = Description;

            await _dbContext.SaveChangesAsync(token);
        }

        public CoursesRepository(CourseMasterDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
