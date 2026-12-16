using CourseMaster.Application.Extensions;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Files.Handlers.SendForModeration
{
    internal class SendFileForModerationCommandHandler
        : ICommandHandler<SendFileForModerationCommand>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IWriteCourseFilesRepository _writeFilesRepository;

        private readonly IReadCourseFilesRepository _readFilesRepository;
        public async Task HandleAsync(
            SendFileForModerationCommand command, 
            CancellationToken token)
        {
            var file = await _readFilesRepository.GetFileByIdAsync(command.Id, token);

            if (file.Status != Domain.Enums.CourseFileStatus.AcceptedByAuthor)
                throw new BadRequestException(
                    "Only files that have been accepted by the course author may be submitted for moderation!"
                    );

            if ((file.AdderId != _httpContext.GetUserId()))
                throw new ForbidException(
                    "Only the user who added the file can submit it for moderation!"
                    );

            await _writeFilesRepository.SendFileForModeration(command.Id, token);
        }

        public SendFileForModerationCommandHandler(
                IHttpContextAccessor httpContext,
                IWriteCourseFilesRepository writeFilesRepository,
                IReadCourseFilesRepository readFilesRepository
            )
        {
            _httpContext = httpContext;

            _writeFilesRepository = writeFilesRepository;
            _readFilesRepository = readFilesRepository;
        }
    }
}
