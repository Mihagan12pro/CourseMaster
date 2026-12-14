using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.Resubmit
{
    internal class ResubmitCommandHandler
        : ICommandHandler<ResubmitCommand>
    {
        private readonly ICoursesRepository _repository;
        private readonly IHttpContextAccessor _httpContext;

        public async Task HandleAsync(ResubmitCommand command, CancellationToken token)
        {
            if (!await _repository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.Id, token))
                throw new Exception("Only author can reopen course!");

            await _repository.ResubmitCourseAsync(
                command.Id, 
                token
            );
        }

        public ResubmitCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository repository)
        {
            _httpContext = httpContext;

            _repository = repository;
        }
    }
}
