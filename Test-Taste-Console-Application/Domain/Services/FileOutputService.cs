using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    public class FileOutputService : IFileOutputService
    {
        private readonly IPlanetService _planetService;
        private readonly IMoonService _moonService;
        private readonly string _outputFolder;

        public FileOutputService(IPlanetService planetService, IMoonService moonService)
            : this(planetService, moonService, PathName.PathToOutputFolder)
        {
        }

        public FileOutputService(IPlanetService planetService, IMoonService moonService, string outputFolder)
        {
            _planetService = planetService;
            _moonService = moonService;
            _outputFolder = outputFolder;
        }

        public void OutputAllPlanetsAndTheirMoonsToFile()
        {
            var rows = new List<string[]>
            {
                new[] { OutputString.PlanetId, OutputString.PlanetSemiMajorAxis, OutputString.TotalMoons, OutputString.MoonId }
            };

            foreach (var planet in _planetService.GetAllPlanets())
            {
                var semiMajorAxis = planet.SemiMajorAxis.ToString(CultureInfo.InvariantCulture);
                var totalMoons = planet.Moons.Count.ToString(CultureInfo.InvariantCulture);

                if (!planet.HasMoons())
                {
                    rows.Add(new[] { planet.Id, semiMajorAxis, totalMoons, string.Empty });
                    continue;
                }

                rows.AddRange(planet.Moons.Select(moon => new[] { planet.Id, semiMajorAxis, totalMoons, moon.Id }));
            }

            WriteCsv(PathName.AllPlanetsAndTheirMoonsFile, rows);
        }

        public void OutputAllMoonsAndTheirMassToFile()
        {
            var rows = new List<string[]>
            {
                new[] { OutputString.MoonId, OutputString.MoonMassValue, OutputString.MoonMassExponent }
            };

            rows.AddRange(_moonService.GetAllMoons().Select(moon => new[]
            {
                moon.Id,
                moon.MassValue.ToString(CultureInfo.InvariantCulture),
                moon.MassExponent.ToString(CultureInfo.InvariantCulture)
            }));

            WriteCsv(PathName.AllMoonsAndTheirMassFile, rows);
        }

        public void OutputAllPlanetsAndTheirAverageMoonTemperatureToFile()
        {
            var rows = new List<string[]>
            {
                new[]
                {
                    OutputString.PlanetId, OutputString.PlanetMoonAverageTemperatureKelvin,
                    OutputString.PlanetMoonAverageTemperatureCelsius, OutputString.MoonsWithKnownTemperature,
                    OutputString.TotalMoons
                }
            };

            rows.AddRange(_planetService.GetAllPlanets().Where(planet => planet.HasMoons()).Select(planet => new[]
            {
                planet.Id,
                TemperatureConverter.FormatKelvin(planet.AverageMoonTemperature),
                TemperatureConverter.FormatCelsius(planet.AverageMoonTemperature),
                planet.TotalMoonsWithKnownTemperature.ToString(CultureInfo.InvariantCulture),
                planet.Moons.Count.ToString(CultureInfo.InvariantCulture)
            }));

            WriteCsv(PathName.AllPlanetsAndTheirAverageMoonTemperatureFile, rows);
        }

        private void WriteCsv(string fileName, IEnumerable<string[]> rows)
        {
            if (!Directory.Exists(_outputFolder))
            {
                Directory.CreateDirectory(_outputFolder);
                Console.WriteLine($"{OutputString.FolderCreated}{_outputFolder}");
            }

            var path = Path.Combine(_outputFolder, fileName);
            var content = new StringBuilder();
            foreach (var row in rows)
            {
                content.AppendLine(string.Join(",", row.Select(CsvEscape)));
            }

            File.WriteAllText(path, content.ToString(), new UTF8Encoding(true));
            Console.WriteLine($"{OutputString.FileCreated}{path}");
        }

        private static string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            return value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;
        }
    }
}
