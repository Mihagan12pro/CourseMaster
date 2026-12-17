using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Files.Handlers.Download
{
    internal class DownloadFileCommandHandler
        : ICommandHandler<DownloadFileCommand, DownloadFileDto>
    {
        private readonly IReadCourseFilesRepository _readCourseFilesRepository;

        public async Task<DownloadFileDto> HandleAsync(
            DownloadFileCommand command, 
            CancellationToken token)
        {
            var file = await _readCourseFilesRepository.GetFileByIdAsync(
                command.Id, 
                token
            );

            return new DownloadFileDto(file.Path);
        }

        public DownloadFileCommandHandler(IReadCourseFilesRepository readCourseFilesRepository)
        {
            _readCourseFilesRepository = readCourseFilesRepository;
        }
    }
}
