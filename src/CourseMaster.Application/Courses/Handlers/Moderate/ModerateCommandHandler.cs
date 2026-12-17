using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Enums;

namespace CourseMaster.Application.Courses.Handlers.Moderate
{
    internal class ModerateCommandHandler : ICommandHandler<ModerateCommand>
    {
        private readonly IWriteCourseFilesRepository _writeFilesRepository;
        private readonly IModeratedSolutionsRepository _moderatedSolutionsRepository;

        public async Task HandleAsync(
            ModerateCommand command,
            CancellationToken token)
        {
            await _moderatedSolutionsRepository.ModerateAsync(command, token);

            if (command.IsAccepted)
            {
                await _writeFilesRepository.ChangeFilesStatusAsync(
                    command.Id,
                    CourseFileStatus.SentForModeration,
                    CourseFileStatus.AcceptedByAdmin,
                    token
                );

                return;
            }

            await _writeFilesRepository.ChangeFilesStatusAsync(
                    command.Id,
                    CourseFileStatus.SentForModeration,
                    CourseFileStatus.RejectedByAdmin,
                    token
                );
        }

        public ModerateCommandHandler(
            IWriteCourseFilesRepository writeFilesRepository,
            IModeratedSolutionsRepository moderatedSolutionsRepository)
        {
            _moderatedSolutionsRepository = moderatedSolutionsRepository;
            _writeFilesRepository = writeFilesRepository;
        }
    }
}
