using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Test_Taste_Console_Application.Domain.DataTransferObjects;

namespace Test_Taste_Console_Application.Domain.Objects
{
    public class Planet
    {
        public string Id { get; set; }
        public double SemiMajorAxis { get; set; }
        public ICollection<Moon> Moons { get; set; }

        public float? AverageMoonTemperature
        {
            get
            {
                var knownTemperatures = Moons?
                    .Where(moon => moon.HasKnownTemperature)
                    .Select(moon => moon.AverageTemperature.Value)
                    .ToList();

                return knownTemperatures == null || knownTemperatures.Count == 0
                    ? (float?)null
                    : knownTemperatures.Average();
            }
        }

        public int TotalMoonsWithKnownTemperature => Moons?.Count(moon => moon.HasKnownTemperature) ?? 0;

        public Planet(PlanetDto planetDto, IEnumerable<Moon> moons)
        {
            Id = planetDto.Id;
            SemiMajorAxis = planetDto.SemiMajorAxis;
            Moons = new Collection<Moon>(moons?.ToList() ?? new List<Moon>());
        }

        public Planet(PlanetDto planetDto)
        {
            Id = planetDto.Id;
            SemiMajorAxis = planetDto.SemiMajorAxis;
            Moons = new Collection<Moon>();
            if(planetDto.Moons != null)
            {
                foreach (MoonDto moonDto in planetDto.Moons)
                {
                    Moons.Add(new Moon(moonDto));
                }
            }
        }

        public Boolean HasMoons()
        {
            return (Moons != null && Moons.Count > 0);
        }
    }
}
