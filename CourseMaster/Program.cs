using CourseMaster.Application;
using CourseMaster.Application.Auth;
using CourseMaster.Infrastructure.Database;
using CourseMaster.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace CourseMaster
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddAuthorization();

            builder.Services.AddSwaggerGen();

            builder.Services.AddDatabaseServices(builder.Configuration);
            builder.Services.AddBusinessServices();
            builder.Services.AddSecurityServices();

            builder.Services
                .AddOptions<JwtSymmetric>()
                .BindConfiguration(JwtSymmetric.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.AddServerHeader = false;
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CourseMasterDbContext>();

                db.Database.Migrate();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
