using System;
using System.IO;
using Newtonsoft.Json.Linq;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Utilities
{
    public class ApiKeyProvider
    {
        private readonly Lazy<string> _apiKey;

        public ApiKeyProvider() : this(Environment.GetEnvironmentVariable, AppContext.BaseDirectory)
        {
        }

        public ApiKeyProvider(Func<string, string> getEnvironmentVariable, string baseDirectory)
        {
            _apiKey = new Lazy<string>(() => ResolveApiKey(getEnvironmentVariable, baseDirectory));
        }

        public string GetApiKey() => _apiKey.Value;

        private static string ResolveApiKey(Func<string, string> getEnvironmentVariable, string baseDirectory)
        {
            var fromEnvironment = getEnvironmentVariable(ApiKeySettings.EnvironmentVariableName);
            if (!string.IsNullOrWhiteSpace(fromEnvironment))
            {
                return fromEnvironment.Trim();
            }

            foreach (var directory in new[] { baseDirectory, Environment.CurrentDirectory })
            {
                var path = Path.Combine(directory, ConfigurationFileName.LocalSettings);
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    var key = JObject.Parse(File.ReadAllText(path))[ApiKeySettings.SettingsPropertyName]?.ToString();
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        return key.Trim();
                    }
                }
                catch (Exception exception) when (exception is Newtonsoft.Json.JsonException || exception is IOException)
                {
                    throw new InvalidOperationException($"{ExceptionMessage.SettingsFileUnreadable}{path}: {exception.Message}", exception);
                }
            }

            throw new InvalidOperationException(ExceptionMessage.ApiKeyMissing);
        }
    }
}
