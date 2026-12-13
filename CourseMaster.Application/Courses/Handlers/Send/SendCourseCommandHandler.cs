using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Handlers.Send
{
    internal class SendCourseCommandHandler : ICommandHandler<SendCourseCommand>
    {
        private readonly IModeratedSolutionsRepository _repository;

        public async Task HandleAsync(
            SendCourseCommand command,
            CancellationToken token)
                => await _repository.SendForModerationAsync(command.Id, token);

        public SendCourseCommandHandler(IModeratedSolutionsRepository repository)
        {
            _repository = repository;
        }
    }
}
