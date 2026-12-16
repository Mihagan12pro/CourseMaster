using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Application.Files.Contracts;
using CourseMaster.Application.Files.Reppositories;
using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Files.Handlers.GetFilesByCourse
{
    internal class GetFilesByCourseCommandHandler
        : ICommandHandler<GetFilesByCourseCommand, PaginatedCourseFilesDto>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly ICoursesRepository _coursesRepository;
        private readonly IReadCourseFilesRepository _readCourseFilesRepository;

        public async Task<PaginatedCourseFilesDto> HandleAsync(
            GetFilesByCourseCommand command,
            CancellationToken token)
        {
            IEnumerable<CourseFile> files = null;

            switch (_httpContext.GetRole())
            {
                case Roles.Admin:
                    {
                        files = await _readCourseFilesRepository.GetCourseFilesForAdminAsync(
                            command.CourseId,
                            command.Pagination.PageSize,
                            command.Pagination.Skip,
                            token
                        );

                        break;
                    }
                
                case Roles.Teacher:
                    {
                        if (await _coursesRepository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.CourseId, token))
                        {
                            files = await _readCourseFilesRepository.GetCourseFilesForAuthorAsync(
                               command.CourseId,
                               command.Pagination.PageSize,
                               command.Pagination.Skip,
                               token
                       );
                        }
                        else
                        {
                            files = await _readCourseFilesRepository.GetCourseFilesAsync(
                               command.CourseId,
                               command.Pagination.PageSize,
                               command.Pagination.Skip,
                               token
                       );
                        }

                        break;
                    }

                default:
                    throw new ForbidException("Invalid role!");
            }

            return new PaginatedCourseFilesDto(
                files.Count(),
                command.Pagination.Page,
                command.Pagination.PageSize,
                files.Select(c => new GetFileDto(
                      c.Id,
                      c.Name,
                      c.Status)
                )
          );
        }

        public GetFilesByCourseCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository coursesRepository,
            IReadCourseFilesRepository readCourseFilesRepository)
        {
            _httpContext = httpContext;

            _readCourseFilesRepository = readCourseFilesRepository;
            _coursesRepository = coursesRepository;
        }
    }
}
