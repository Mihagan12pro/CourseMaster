using CourseMaster.Application.Auth;
using CourseMaster.Application.Courses;
using CourseMaster.Infrastructure.Database.Auth;
using CourseMaster.Infrastructure.Database.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CourseMaster.Infrastructure.Database
{
    public static class DependenciesInjection
    {
        public static IServiceCollection AddDatabaseServices(
            this IServiceCollection services,
           IConfiguration configuration)
        {
            services.AddDbContext<CourseMasterDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<ICoursesRepository, CoursesRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IModeratedSolutionsRepository, ModeratedSolutionsRepository>();
            services.AddScoped<ICourseFilesRepository, CourseFilesRepository>();

            return services;
        }
    }
}
