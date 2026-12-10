using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;
        private readonly IMoonService _moonService;

        private Collection<Planet> _cachedPlanets;

        public PlanetService(HttpClientService httpClientService, IMoonService moonService)
        {
            _httpClientService = httpClientService;
            _moonService = moonService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            if (_cachedPlanets != null) return _cachedPlanets;

            var allPlanetsWithTheirMoons = new Collection<Planet>();

            var content = _httpClientService.GetContent(UriPath.GetAllPlanetsWithMoonsQueryParameters);

            var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

            if (results == null) return allPlanetsWithTheirMoons;

            var allMoonsById = _moonService.GetAllMoons()
                .Where(moon => !string.IsNullOrEmpty(moon.Id))
                .GroupBy(moon => moon.Id, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            foreach (var planet in results.Bodies)
            {
                var moonsOfPlanet = new Collection<Moon>();
                if (planet.Moons != null)
                {
                    foreach (var moonReference in planet.Moons)
                    {
                        var moon = FindMoon(moonReference, allMoonsById);
                        if (moon != null) moonsOfPlanet.Add(moon);
                    }
                }

                allPlanetsWithTheirMoons.Add(new Planet(planet, moonsOfPlanet));
            }

            _cachedPlanets = allPlanetsWithTheirMoons;
            return allPlanetsWithTheirMoons;
        }

        private Moon FindMoon(MoonDto moonReference, IReadOnlyDictionary<string, Moon> allMoonsById)
        {
            if (string.IsNullOrEmpty(moonReference.Rel))
            {
                Logger.Instance.Warn($"{LoggerMessage.MoonWithoutLink}{moonReference.Id}");
                return null;
            }

            if (allMoonsById.TryGetValue(moonReference.URLId, out var moon)) return moon;

            var moonContent = _httpClientService.GetContent(UriPath.GetMoonByIdQueryParameters + moonReference.URLId);
            var moonDto = JsonConvert.DeserializeObject<MoonDto>(moonContent);
            return moonDto == null ? null : new Moon(moonDto);
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            for (int i = 0; i < normalizedString.Length; i++)
            {
                char c = normalizedString[i];
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC);
        }
    }
}
