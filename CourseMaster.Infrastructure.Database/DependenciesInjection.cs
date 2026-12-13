using CourseMaster.Application.Courses;
using CourseMaster.Application.Courses.Handlers;
using CourseMaster.Infrastructure.Database.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Infrastructure.Database
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
           IConfiguration configuration)
        {
            services.AddDbContext<CourseMasterDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<ICoursesRepository, CoursesRepository>();
            services.AddScoped<IModeratedSolutionsRepository, ModeratedSolutionsRepository>();

            return services;
        }
    }
}
