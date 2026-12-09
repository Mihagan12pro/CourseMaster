namespace CourseMaster.Application.Courses.Handlers.Create
{
    internal class CreateCourseCommandHandler : ICommandHandler<CreateCourseCommand, Guid>
    {
        public async Task<Guid> HandleAsync(
            CreateCourseCommand command, 
            CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}
