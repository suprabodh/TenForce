using System;
using System.Linq;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    public class ScreenOutputService : IOutputService
    {
        private readonly IPlanetService _planetService;

        private readonly IMoonService _moonService;

        public ScreenOutputService(IPlanetService planetService, IMoonService moonService)
        {
            _planetService = planetService;
            _moonService = moonService;
        }

        public void OutputAllPlanetsAndTheirMoonsToConsole()
        {
            var planets = _planetService.GetAllPlanets().ToArray();

            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoPlanetsFound);
                return;
            }

            var columnSizesForPlanets = new[] { 20, 20, 30, 20 };
            var columnLabelsForPlanets = new[]
            {
                OutputString.PlanetNumber, OutputString.PlanetId, OutputString.PlanetSemiMajorAxis,
                OutputString.TotalMoons
            };

            var columnSizesForMoons = new[] { 20, 70 + 2 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId
            };

            for (int i = 0, j = 1; i < planets.Length; i++, j++)
            {
                ConsoleWriter.CreateLine(columnSizesForPlanets);

                ConsoleWriter.CreateText(columnLabelsForPlanets, columnSizesForPlanets);

                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Id),
                        planets[i].SemiMajorAxis.ToString(),
                        planets[i].Moons.Count.ToString()
                    },
                    columnSizesForPlanets);

                ConsoleWriter.CreateLine(columnSizesForPlanets);
                ConsoleWriter.CreateText(columnLabelsForMoons, columnSizesForMoons);

                for (int k = 0, l = 1; k < planets[i].Moons.Count; k++, l++)
                {
                    ConsoleWriter.CreateText(
                        new[]
                        {
                            l.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Moons.ElementAt(k).Id)
                        },
                        columnSizesForMoons);
                }

                ConsoleWriter.CreateLine(columnSizesForMoons);
                ConsoleWriter.CreateEmptyLines(2);
            }
        }

        public void OutputAllMoonsAndTheirMassToConsole()
        {
            var moons = _moonService.GetAllMoons().ToArray();
            
            if (!moons.Any())
            {
                Console.WriteLine(OutputString.NoMoonsFound);
                return;
            }

            var columnSizesForMoons = new[] { 20, 20, 30, 20 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId, OutputString.MoonMassExponent, OutputString.MoonMassValue
            };

            ConsoleWriter.CreateHeader(columnLabelsForMoons, columnSizesForMoons);

            for (int i = 0, j = 1; i < moons.Length; i++, j++)
            {
                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(moons[i].Id),
                        moons[i].MassExponent.ToString(), moons[i].MassValue.ToString()
                    },
                    columnSizesForMoons);
            }

            ConsoleWriter.CreateLine(columnSizesForMoons);
            ConsoleWriter.CreateEmptyLines(2);
        }

        public void OutputAllPlanetsAndTheirAverageMoonTemperatureToConsole()
        {
            var planets = _planetService.GetAllPlanets().Where(planet => planet.HasMoons()).ToArray();
            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoPlanetsWithMoonsFound);
                return;
            }

            var columnSizes = new[] { 20, 30, 30, 30 };
            var columnLabels = new[]
            {
                OutputString.PlanetId, OutputString.PlanetMoonAverageTemperatureKelvin,
                OutputString.PlanetMoonAverageTemperatureCelsius, OutputString.MoonsWithKnownTemperature
            };

            ConsoleWriter.CreateHeader(columnLabels, columnSizes);

            foreach (Planet planet in planets)
            {
                ConsoleWriter.CreateText(
                    new[]
                    {
                        CultureInfoUtility.TextInfo.ToTitleCase(planet.Id),
                        TemperatureConverter.FormatKelvin(planet.AverageMoonTemperature),
                        TemperatureConverter.FormatCelsius(planet.AverageMoonTemperature),
                        $"{planet.TotalMoonsWithKnownTemperature} of {planet.Moons.Count}"
                    },
                    columnSizes);
            }

            ConsoleWriter.CreateLine(columnSizes);
            Console.WriteLine(OutputString.UnknownTemperatureNote);
            ConsoleWriter.CreateEmptyLines(2);
        }
    }
}
