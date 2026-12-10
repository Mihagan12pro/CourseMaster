using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Handlers.Send
{
    internal class SendCourseCommandHandler : ICommandHandler<SendCourseCommand>
    {
        private readonly ICoursesRepository _repository;

        public async Task HandleAsync(
            SendCourseCommand command,
            CancellationToken token)
                => await _repository.ChangeCourseStatusAsync(command.Id, CourseStatus.Moderating, token);

        public SendCourseCommandHandler(ICoursesRepository repository)
        {
            _repository = repository;
        }
    }
}
