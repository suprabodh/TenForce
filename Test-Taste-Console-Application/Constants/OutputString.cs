namespace Test_Taste_Console_Application.Constants
{
    public class OutputString
    {
        public const string PlanetNumber = "Planet's Number";
        public const string PlanetSemiMajorAxis = "Planet's Semi-Major Axis";
        public const string PlanetId = "Planet's Id";
        public const string TotalMoons = "Total Moons";
        public const string MoonNumber = "Moon's Number";
        public const string MoonId = "Moon's Id";
        public const string MoonMassExponent = "Moon's Mass Exponent";
        public const string MoonMassValue = "Moon's Mass Value";
        public const string PlanetMoonAverageTemperatureKelvin = "Average Moon Temperature (K)";
        public const string PlanetMoonAverageTemperatureCelsius = "Average Moon Temperature (°C)";
        public const string MoonsWithKnownTemperature = "Moons With Known Temperature";
        public const string NoTemperatureData = "no data";
        public const string NoPlanetsWithMoonsFound = "No planets with moons found.";
        public const string UnknownTemperatureNote =
            "Note: the API reports 0 K for moons without a measured temperature; those moons are left out of the average.";
        public const string NoMoonsFound = "No moons found.";
        public const string NoPlanetsFound = "No planets found.";
        public const string FileCreated = "The file is created in: ";
        public const string LoadingData = "Loading data from the Solar System OpenData API...";
        public const string DataLoaded = "Data loaded: ";
        public const string WritingDataToConsole = "Writing data to the console...";
        public const string WritingDataToFiles = "Writing data to files...";
        public const string Finished = "Finished.";
        public const string FolderCreated = "The folder is created in: ";
    }
}
