namespace Test_Taste_Console_Application.Constants
{
    public static class ExceptionMessage
    {
        public const string FileOutputOperationFailed = "The file output operation failed with the following error: ";

        public const string ScreenOutputOperationFailed =
            "The screen output operation failed with the following error: ";

        public const string ApiKeyMissing =
            "No API key found. Set the SOLAR_SYSTEM_API_KEY environment variable, or add \"SolarSystemApiKey\" to appsettings.Local.json. See README.md.";

        public const string ApiKeyRejected =
            "The API rejected the request (401 Unauthorized). Check that SOLAR_SYSTEM_API_KEY holds a valid key.";

        public const string ApiRateLimited = "The API rate limit was reached (429 Too Many Requests). Wait a moment and try again.";

        public const string ApiRequestFailed = "The API request failed with status ";

        public const string ApiUnreachable = "The API could not be reached: ";

        public const string SettingsFileUnreadable = "Could not read the settings file ";
    }
}
