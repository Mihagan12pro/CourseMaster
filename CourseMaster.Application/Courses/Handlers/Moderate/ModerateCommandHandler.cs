using CourseMaster.Application.Courses.Repositories;

namespace CourseMaster.Application.Courses.Handlers.Moderate
{
    internal class ModerateCommandHandler : ICommandHandler<ModerateCommand>
    {
        private readonly IModeratedSolutionsRepository _repository;

        public async Task HandleAsync(
            ModerateCommand command,
            CancellationToken token)
                => await _repository.ModerateAsync(command, token);

        public ModerateCommandHandler(IModeratedSolutionsRepository repository)
        {
            _repository = repository;
        }
    }
}
