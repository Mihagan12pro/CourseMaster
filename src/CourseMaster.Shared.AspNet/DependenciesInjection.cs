using CourseMaster.Shared.AspNet.Services.Files;
using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Shared.AspNet
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddAspNetServices(this IServiceCollection services)
        {
            services.AddScoped<IFilesService, FilesServiceV2>();

            return services;
        }
    }
}
