
using CourseMaster.Application;
using CourseMaster.CustomMiddlewares;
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

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddSwaggerGen();

            builder.Services.AddDatabaseServices(builder.Configuration);
            builder.Services.AddBusinessServices();
            builder.Services.AddSecurityServices();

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

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
