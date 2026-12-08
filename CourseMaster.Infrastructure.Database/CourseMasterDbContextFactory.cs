using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Infrastructure.Database
{
    public class CourseMasterDbContextFactory
        : IDesignTimeDbContextFactory<CourseMasterDbContext>
    {
        public CourseMasterDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration
                .GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<CourseMasterDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return new CourseMasterDbContext(options);
        }
    }
}
