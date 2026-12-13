namespace CourseMaster.Application.Courses.Handlers.Resubmit
{
    internal class ResubmitCommandHandler
        : ICommandHandler<ResubmitCommand>
    {
        private readonly ICoursesRepository _repository;

        public async Task HandleAsync(ResubmitCommand command, CancellationToken token)
            => await _repository.ResubmitCourseAsync(command.Id, token);

        public ResubmitCommandHandler(ICoursesRepository repository)
        {
            _repository = repository;
        }
    }
}
