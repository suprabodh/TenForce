using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    public class MoonService : IMoonService
    {
        private readonly HttpClientService _httpClientService;

        private Collection<Moon> _cachedMoons;

        public MoonService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Moon> GetAllMoons()
        {
            if (_cachedMoons != null) return _cachedMoons;

            var content = _httpClientService.GetContent(UriPath.GetAllMoonsWithMassQueryParameters);

            var allMoons = new Collection<Moon>();
            var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);

            if (results == null) return new Collection<Moon>();

            foreach (MoonDto moonDto in results.Bodies.Where(IsMoon))
            {
                allMoons.Add(new Moon(moonDto));
            }

            _cachedMoons = allMoons;
            return allMoons;
        }

        private static bool IsMoon(MoonDto moonDto) =>
            moonDto != null &&
            (string.IsNullOrEmpty(moonDto.BodyType) ||
             string.Equals(moonDto.BodyType, UriPath.MoonBodyType, StringComparison.OrdinalIgnoreCase));
    }
}
