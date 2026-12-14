using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.Send
{
    internal class SendCourseCommandHandler : ICommandHandler<SendCourseCommand>
    {
        private readonly IModeratedSolutionsRepository _moderatedSolutionsRepository;
        private readonly ICoursesRepository _coursesRepository;
        private readonly IHttpContextAccessor _httpContext;

        public async Task HandleAsync(
            SendCourseCommand command,
            CancellationToken token)
        {
            if (!await _coursesRepository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.Id, token))
                throw new Exception("Only author can edit course card!");

            await _moderatedSolutionsRepository.SendForModerationAsync(
                command.Id, 
                token
            );
        }

        public SendCourseCommandHandler(
            IHttpContextAccessor httpContext,
            IModeratedSolutionsRepository moderatedSolutionsRepository,
            ICoursesRepository coursesRepository)
        {
            _httpContext = httpContext;

            _moderatedSolutionsRepository = moderatedSolutionsRepository;
            _coursesRepository = coursesRepository;
        }
    }
}
