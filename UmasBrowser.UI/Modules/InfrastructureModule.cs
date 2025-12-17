using Autofac;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using UmasBrowser.UI.DataBase;
using UmasBrowser.UI.Helpers;

namespace UmasBrowser.UI.Modules
{
    public class InfrastructureModule(IConfiguration configuration) : Module
    {


        protected override void Load(ContainerBuilder builder)
        {
            var databaseEnvironmentString = configuration["UmasBrowser:DataBase"];
            var databaseEnvironment = databaseEnvironmentString.ToEnvironment();

            var connectionString = configuration[$"UmasBrowser:{databaseEnvironment.ToConfigString()}:ConnectionString"];

            builder.Register(c => databaseEnvironment)
                .AsSelf()
                .SingleInstance();

            // Register DbContext
            builder.Register(c =>
                {
                    var optionsBuilder = new DbContextOptionsBuilder<UmasBrowserDbContext>();
                    optionsBuilder.UseSqlServer(connectionString);
                    optionsBuilder.EnableSensitiveDataLogging();
                    return new UmasBrowserDbContext(optionsBuilder.Options);
                })
                .AsSelf()
                .InstancePerLifetimeScope();
        }
    }
}