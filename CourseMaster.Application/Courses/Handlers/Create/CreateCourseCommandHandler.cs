namespace CourseMaster.Application.Courses.Handlers.Create
{
    internal class CreateCourseCommandHandler : ICommandHandler<CreateCourseCommand, Guid>
    {
        private readonly ICoursesRepository _repository;

        public async Task<Guid> HandleAsync(
            CreateCourseCommand command, 
            CancellationToken token)
        {
            Guid id = await _repository.AddAsync(token);

            return id;
        }

        public CreateCourseCommandHandler(ICoursesRepository repository)
        {
            _repository = repository;
        }
    }
}
