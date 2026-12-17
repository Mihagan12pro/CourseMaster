using CourseMaster.Application.Courses.Handlers.Moderate;
using CourseMaster.Domain.ValueObjects;

namespace CourseMaster.Application.Courses.Repositories
{
    public interface IModeratedSolutionsRepository
    {
        Task<ModerationSolution> GetLastAsync(
            Guid courseId, 
            CancellationToken token);

        Task SendForModerationAsync(
            Guid id,
            CancellationToken token);

        Task ModerateAsync(
            ModerateCommand command,
            CancellationToken token);
    }
}
