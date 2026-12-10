using System;
using System.IO;
using System.Linq;
using System.Reflection;
using log4net;
using log4net.Config;
using Microsoft.Extensions.DependencyInjection;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application
{
    class Program
    {
        static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            if (!HasApiKey(serviceCollection))
            {
                Environment.ExitCode = 1;
                return;
            }
            
            RunServiceOperations(serviceCollection);
        }

        private static void RunServiceOperations(IServiceCollection serviceCollection)
        {
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var screenOutputService = serviceProvider.GetService<IOutputService>();
            var fileOutputService = serviceProvider.GetService<IFileOutputService>();
            var planetService = serviceProvider.GetService<IPlanetService>();

            try
            {
                Console.WriteLine(OutputString.LoadingData);
                var planets = planetService.GetAllPlanets().ToArray();
                Console.WriteLine($"{OutputString.DataLoaded}{planets.Length} planets, {planets.Sum(planet => planet.Moons.Count)} moons.");
                ConsoleWriter.CreateEmptyLines(1);

                Console.WriteLine(OutputString.WritingDataToConsole);
                screenOutputService.OutputAllPlanetsAndTheirAverageMoonTemperatureToConsole();
                screenOutputService.OutputAllMoonsAndTheirMassToConsole();
                screenOutputService.OutputAllPlanetsAndTheirMoonsToConsole();
            }
            catch (Exception exception)
            {
                Environment.ExitCode = 1;
                Logger.Instance.Error($"{LoggerMessage.ScreenOutputOperationFailed}{exception.Message}");
                Console.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                System.Diagnostics.Debug.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                serviceProvider.Dispose();
                return;
            }

            try
            {
                Console.WriteLine(OutputString.WritingDataToFiles);
                fileOutputService.OutputAllPlanetsAndTheirAverageMoonTemperatureToFile();
                fileOutputService.OutputAllMoonsAndTheirMassToFile();
                fileOutputService.OutputAllPlanetsAndTheirMoonsToFile();
                Console.WriteLine(OutputString.Finished);
            }
            catch (Exception exception)
            {
                Environment.ExitCode = 1;
                Logger.Instance.Error($"{LoggerMessage.FileOutputOperationFailed}{exception.Message}");
                Console.WriteLine($"{ExceptionMessage.FileOutputOperationFailed}{exception.Message}");
                System.Diagnostics.Debug.WriteLine($"{ExceptionMessage.FileOutputOperationFailed}{exception.Message}");
            }

            serviceProvider.Dispose();
        }

        private static bool HasApiKey(IServiceCollection serviceCollection)
        {
            using var serviceProvider = serviceCollection.BuildServiceProvider();
            try
            {
                serviceProvider.GetRequiredService<ApiKeyProvider>().GetApiKey();
                return true;
            }
            catch (InvalidOperationException exception)
            {
                Logger.Instance.Error(exception.Message);
                Console.WriteLine(exception.Message);
                return false;
            }
        }

        private static void ConfigureServices(IServiceCollection serviceCollection)
        {
            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(ConfigurationFileName.Logger));
            serviceCollection.AddSingleton<ApiKeyProvider>();
            serviceCollection.AddHttpClient<HttpClientService>();
            serviceCollection.AddSingleton<IPlanetService, PlanetService>();
            serviceCollection.AddSingleton<IOutputService, ScreenOutputService>();
            serviceCollection.AddSingleton<IFileOutputService, FileOutputService>();
            serviceCollection.AddSingleton<IMoonService, MoonService>();
        }
    }
}
