namespace CourseMaster.Application.Courses.Handlers.Moderate
{
    internal class ModerateCommandHandler : ICommandHandler<ModerateCommand>
    {
        private readonly ICoursesRepository _repository;

        public async Task HandleAsync(
            ModerateCommand command,
            CancellationToken token)
                => await _repository.ModerateAsync(command, token);

        public ModerateCommandHandler(ICoursesRepository repository)
        {
            _repository = repository;
        }
    }
}
