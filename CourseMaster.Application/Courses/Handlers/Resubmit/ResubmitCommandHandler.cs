using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;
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
                throw new BadRequestException("Only author can reopen course!");

            await _coursesRepository.ResubmitCourseAsync(
                command.Id, 
                token
            );

            await _writeFilesRepository.ChangeFilesStatusAsync(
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
