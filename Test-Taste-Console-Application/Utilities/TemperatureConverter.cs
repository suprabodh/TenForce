using System.Globalization;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Utilities
{
    public static class TemperatureConverter
    {
        private const float KelvinToCelsiusOffset = 273.15f;

        public static float KelvinToCelsius(float kelvin) => kelvin - KelvinToCelsiusOffset;

        public static string FormatKelvin(float? kelvin) =>
            kelvin.HasValue ? kelvin.Value.ToString("0.00", CultureInfo.InvariantCulture) : OutputString.NoTemperatureData;

        public static string FormatCelsius(float? kelvin) =>
            kelvin.HasValue ? KelvinToCelsius(kelvin.Value).ToString("0.00", CultureInfo.InvariantCulture) : OutputString.NoTemperatureData;
    }
}
