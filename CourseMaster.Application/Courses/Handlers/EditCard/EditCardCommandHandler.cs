using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Courses.Handlers.EditCard
{
    internal class EditCardCommandHandler
        : ICommandHandler<EditCardCommand>
    {
        private readonly ICoursesRepository _coursesRepository;

        public async Task HandleAsync(
            EditCardCommand command,
            CancellationToken token)
                => await _coursesRepository.EditCourseCard(command.Id, command.Titie, command.Description, token);

        public EditCardCommandHandler(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }
    }
}
