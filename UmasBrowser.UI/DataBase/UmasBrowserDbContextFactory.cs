using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UmasBrowser.UI.Helpers;
using Microsoft.Extensions.Configuration;

namespace UmasBrowser.UI.DataBase
{
    public class UmasBrowserDbContextFactory : IDesignTimeDbContextFactory<UmasBrowserDbContext>
    {
        public UmasBrowserDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), @"..\UmasBrowser.UI"));

            if (!Directory.Exists(basePath))
            {
                basePath = @"C:\GitHub Test Projects\UmasBrowser\UmasBrowser.UI";
            }

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<UmasBrowserDbContext>();

            var databaseEnvironmentString = configuration["UmasBrowser:DataBase"];
            var databaseEnvironment = databaseEnvironmentString.ToEnvironment();

            var connectionString = configuration[$"UmasBrowser:{databaseEnvironment.ToConfigString()}:ConnectionString"];

            optionsBuilder.UseSqlServer(connectionString);

            return new UmasBrowserDbContext(optionsBuilder.Options);
        }
    }
}
