using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Application
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.Scan(scan => scan
                .FromAssemblyOf<ICommand>()
                .AddClasses(
                    c => c.AssignableTo(typeof(ICommandHandler<>)),
                    publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(
                    c => c.AssignableTo(typeof(ICommandHandler<,>)),
                    publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());

            return services;
        }
    }
}
