using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;

namespace CourseMaster.Application.Files.Handlers.ModerateFile
{
    internal class ModerateFileCommandHandler : ICommandHandler<ModerateFileCommand>
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IReadCourseFilesRepository _readFilesRepository;
        private readonly IWriteCourseFilesRepository _writeFilesRepository;

        public async Task HandleAsync(
            ModerateFileCommand command,
            CancellationToken token)
        {

            var file = await _readFilesRepository.GetFileByIdAsync(
                command.Id, 
                token
            );

            var course = await _coursesRepository.GetByIdAsync(
                file.CourseId, 
                token
            );

            if (course.Status != CourseStatus.Published)
                throw new BadRequestException(
                    "Files can only be moderated for published courses!"
                );

            if (file.Status != CourseFileStatus.SentForModeration)
                throw new BadRequestException(
                   "Only files submitted for moderation can be moderated."
                );

            await _writeFilesRepository.ModerateFileAsync(
                command.Id, 
                command.IsAccepted, 
                token
            );
        }

        public ModerateFileCommandHandler(
            ICoursesRepository coursesRepository,
            IReadCourseFilesRepository readFilesRepository,
            IWriteCourseFilesRepository writeFilesRepository)
        {
            _coursesRepository = coursesRepository;

            _writeFilesRepository = writeFilesRepository;
            _readFilesRepository = readFilesRepository;
        }
    }
}
