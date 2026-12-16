using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Files.Handlers.AddFile
{
    internal class AddFileCommandHandler
        : ICommandHandler<AddFileCommand, Guid>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly ICoursesRepository _coursesRepository;
        private readonly IWriteCourseFilesRepository _courseFilesRepository;

        public async Task<Guid> HandleAsync(
            AddFileCommand command, 
            CancellationToken token)
        {
            Course course = await _coursesRepository.GetByIdAsync(
                command.CourseId, 
                token
            );

            CourseFileStatus status = CourseFileStatus.Draft;

            if (course.Status != CourseStatus.Draft && course.Status != CourseStatus.Published)
                throw new BadRequestException("This course is not avaliable for editing!");

            bool isCoauthor = await _coursesRepository.CheckCourseHasCoauthorAsync(
                _httpContext.GetUserId(), 
                command.CourseId, 
                token);

            if (!isCoauthor)
                throw new ForbidException("This user has no rights for editing this course!");
            else
                status = CourseFileStatus.AcceptedByAuthor;



            NewCourseFileDto newCourseFile = new NewCourseFileDto(
                _httpContext.GetUserId(),
                command.CourseId, 
                status,
                command.FileName, 
                command.Path
            );

            return await _courseFilesRepository.AddAsync(
                newCourseFile, 
                token
            );
        }

        public AddFileCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository coursesRepository,
            IWriteCourseFilesRepository courseFilesRepository)
        {
            _httpContext = httpContext;

            _courseFilesRepository = courseFilesRepository;
            _coursesRepository = coursesRepository;
        }
    }
}
