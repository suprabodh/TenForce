using System.Collections.Generic;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.Objects;

namespace Test_Taste_Console_Application.Domain.Services.Interfaces
{
    public interface IPlanetService
    {
        IEnumerable<Planet> GetAllPlanets();
    }
}
