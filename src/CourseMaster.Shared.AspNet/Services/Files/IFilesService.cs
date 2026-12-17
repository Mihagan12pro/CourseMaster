using Microsoft.AspNetCore.Http;

namespace CourseMaster.Shared.AspNet.Services.Files
{
    public interface IFilesService
    {
        Task<string> SaveAsync(
            IFormFile fileForm,
            CancellationToken token);
    }
}
