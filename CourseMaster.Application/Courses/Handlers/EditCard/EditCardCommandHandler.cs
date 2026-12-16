using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Application.Extensions;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Courses.Handlers.EditCard
{
    internal class EditCardCommandHandler
        : ICommandHandler<EditCardCommand>
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IHttpContextAccessor _httpContext;

        public async Task HandleAsync(
            EditCardCommand command,
            CancellationToken token)
        {
            if (!await _coursesRepository.CheckCourseHasCoauthorAsync(_httpContext.GetUserId(), command.Id, token))
                throw new ForbidException("Only author can edit course card!");

            await _coursesRepository.EditCourseCard(
                command.Id,
                command.Titie,
                command.Description, 
                token
            );
        }

        public EditCardCommandHandler(
            IHttpContextAccessor httpContext,
            ICoursesRepository coursesRepository)
        {
            _httpContext = httpContext;

            _coursesRepository = coursesRepository;
        }
    }
}
