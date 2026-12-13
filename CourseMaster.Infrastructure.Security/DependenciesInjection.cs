using CourseMaster.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Infrastructure.Security
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            services.AddScoped<ISecurityService, SecurityService>();

            return services;
        }
    }
}
