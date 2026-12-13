using CourseMaster.Application.Auth;
using CourseMaster.Application.Services;
using CourseMaster.Infrastructure.Security.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Infrastructure.Security
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            services.AddScoped<ISecurityService, SecurityService>();
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
