using CourseMaster.Application;
using CourseMaster.Application.Auth;
using CourseMaster.CustomMiddlewares;
using CourseMaster.Infrastructure.Database;
using CourseMaster.Infrastructure.Security;
using CourseMaster.Shared.AspNet;
using FileSignatures;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace CourseMaster
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddSwaggerGen(options => 
            {
                var binDirectory = new DirectoryInfo(AppContext.BaseDirectory);
                var files = binDirectory.GetFiles("*.xml");

                foreach (var file in files)
                {
                    options.IncludeXmlComments(file.FullName);
                }

                options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("bearer", document)] = []
                });
            });

            builder.Services.AddDatabaseServices(builder.Configuration);
            builder.Services.AddAspNetServices();
            builder.Services.AddBusinessServices();
            builder.Services.AddSecurityServices();

            builder.Services.AddSingleton<IFileFormatInspector>(
                new FileFormatInspector()
            );

            builder.Services
                .AddOptions<JwtSymmetric>()
                .BindConfiguration(JwtSymmetric.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var jwtToken = new JwtSymmetric();
                var jwtSection = builder.Configuration.GetRequiredSection("JwtSymmetric");

                jwtToken.Issuer = jwtSection.GetRequiredSection("Issuer").Value;
                jwtToken.ExpirationMinutes = int.Parse(jwtSection.GetRequiredSection("ExpirationMinutes").Value);
                jwtToken.SecretKey = jwtSection.GetRequiredSection("SecretKey").Value;
                jwtToken.Audience = jwtSection.GetRequiredSection("Audience").Value;
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ClockSkew = TimeSpan.Zero,

                    ValidateLifetime = true,

                    ValidateIssuer = true,
                    ValidIssuer = jwtToken.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtToken.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtToken.SecretKey)
                    ),

                    RoleClaimType = "role"
                };
            });

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.AddServerHeader = false;
            });


            var app = builder.Build();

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

            app.UseMiddleware<ExceptionsMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
