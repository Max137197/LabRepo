using Unity.Lifetime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Settings.Configuration;
using Serilog.Sinks.File;
using Unity;
using Unity.Microsoft.Logging;
using Repositories;
using Implementations;
using System.Data;
using Npgsql; // Добавлено

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(CreateContainer().Resolve<FormZoo>()); // Предполагается, что FormZoo - ваша главная форма
    }

    private static UnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        container.AddExtension(new LoggingExtension(CreateLoggerFactory()));
        container.RegisterType<IConnectionString, ConnectionString>(new SingletonLifetimeManager());
        container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());
        container.RegisterType<IAnimalRepository, AnimalRepository>(new TransientLifetimeManager());
        container.RegisterType<IFeedRepository, FeedRepository>(new TransientLifetimeManager());
        container.RegisterType<IFeedingAnimalRepository, FeedingAnimalRepository>(new TransientLifetimeManager());
        container.RegisterType<IFeedReplenishmentRepository, FeedReplenishmentRepository>(new TransientLifetimeManager());
        return container;
    }

    private static LoggerFactory CreateLoggerFactory()
    {
        var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(new LoggerConfiguration()
            .ReadFrom.Configuration(new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build())
            .CreateLogger());
        return loggerFactory;
    }
}
