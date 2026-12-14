using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Courses.Handlers.Create
{
    internal class CreateCourseCommandHandler : ICommandHandler<CreateCourseCommand, Guid>
    {
        private readonly ICoursesRepository _repository;
        private readonly IHttpContextAccessor _httpContext;

        public async Task<Guid> HandleAsync(
            CreateCourseCommand command, 
            CancellationToken token)
        {
            Guid id = await _repository.AddAsync(
                _httpContext.GetUserId(),
                token
            );
            

            return id;
        }

        public CreateCourseCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository repository)
        {
            _httpContext = httpContext;

            _repository = repository;
        }
    }
}
