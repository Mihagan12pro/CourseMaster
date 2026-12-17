using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;

namespace CourseMaster.Application.Files.Handlers.GetFile
{
    internal class GetFileCommandHandler : ICommandHandler<GetFileCommand, GetFileDto>
    {
        private readonly IReadCourseFilesRepository _readFilesRepository;

        public async Task<GetFileDto> HandleAsync(
            GetFileCommand command,
            CancellationToken token)
        {
            var file = await _readFilesRepository.GetFileByIdAsync(
                command.Id, 
                token
            );

            return new GetFileDto(
                file.Id, 
                file.Name, 
                file.Status
            );
        }

        public GetFileCommandHandler(IReadCourseFilesRepository readFilesRepository)
        {
            _readFilesRepository = readFilesRepository;
        }
    }
}
