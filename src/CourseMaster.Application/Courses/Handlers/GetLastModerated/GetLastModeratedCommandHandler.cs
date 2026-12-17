using CourseMaster.Application.Courses.Contracts;
using CourseMaster.Application.Courses.Repositories;
using CourseMaster.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Courses.Handlers.GetLastModerated
{
    internal class GetLastModeratedCommandHandler
        : ICommandHandler<GetLastModeratedCommand, GetModerationSolutionDto>
    {
        private readonly IModeratedSolutionsRepository _repository;

        public async Task<GetModerationSolutionDto> HandleAsync(
            GetLastModeratedCommand command,
            CancellationToken token)
        {
            var result = await _repository.GetLastAsync(command.Id, token);

            return new GetModerationSolutionDto(
                result.Id, 
                result.DateTime, 
                result.IsAccepted,
                result.Comment
            );
        }

        public GetLastModeratedCommandHandler(IModeratedSolutionsRepository repository)
        {
            _repository = repository;
        }
    }
}
