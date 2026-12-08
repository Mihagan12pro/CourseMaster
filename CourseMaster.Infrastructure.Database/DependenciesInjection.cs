using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Infrastructure.Database
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            return services;
        }

    }
}
