using CourseMaster.Application.Extensions;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Files.Handlers.GetAdderFiles
{
    internal class GetAdderFilesCommandHandler : ICommandHandler<GetAdderFilesCommand, PaginatedCourseFilesDto>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IReadCourseFilesRepository _readCourseFilesRepository;

        public async Task<PaginatedCourseFilesDto> HandleAsync(
            GetAdderFilesCommand command,
            CancellationToken token)
        {
            var files = await _readCourseFilesRepository.GetFilesByAdderAsync(
                _httpContext.GetUserId(),
                command.Pagination.PageSize,
                command.Pagination.Skip,
                token
            );

            return new PaginatedCourseFilesDto(
                files.Count(),
                command.Pagination.Page,
                command.Pagination.PageSize,
                files.Select(c => new GetFileDto(
                      c.CourseId,
                      c.Name,
                      c.Status)
                ));
        }

        public GetAdderFilesCommandHandler(
            IHttpContextAccessor httpContext,
            IReadCourseFilesRepository readCourseFilesRepository)
        {
            _httpContext = httpContext;

            _readCourseFilesRepository = readCourseFilesRepository;
        }
    }
}
