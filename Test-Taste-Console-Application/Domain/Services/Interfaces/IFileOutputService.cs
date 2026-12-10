namespace Test_Taste_Console_Application.Domain.Services.Interfaces
{
    public interface IFileOutputService
    {
        void OutputAllPlanetsAndTheirMoonsToFile();
        void OutputAllMoonsAndTheirMassToFile();
        void OutputAllPlanetsAndTheirAverageMoonTemperatureToFile();
    }
}
