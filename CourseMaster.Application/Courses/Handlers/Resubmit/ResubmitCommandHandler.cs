using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Courses.Repositories.Files;
using CourseMaster.Application.Extensions;
using CourseMaster.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.Resubmit
{
    internal class ResubmitCommandHandler
        : ICommandHandler<ResubmitCommand>
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IWriteCourseFilesRepository _writeFilesRepository;
        private readonly IHttpContextAccessor _httpContext;

        public async Task HandleAsync(ResubmitCommand command, CancellationToken token)
        {
            if (!await _coursesRepository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.Id, token))
                throw new Exception("Only author can reopen course!");

            await _coursesRepository.ResubmitCourseAsync(
                command.Id, 
                token
            );

            await _writeFilesRepository.ChangeStatusAsync(
                command.Id,
                CourseFileStatus.RejectedByAdmin,
                CourseFileStatus.AcceptedByAuthor,
                token
            );
        }

        public ResubmitCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository repository,
            IWriteCourseFilesRepository writeFilesRepository)
        {
            _httpContext = httpContext;

            _coursesRepository = repository;
            _writeFilesRepository = writeFilesRepository;
        }
    }
}
