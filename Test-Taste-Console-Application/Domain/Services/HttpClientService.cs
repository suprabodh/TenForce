using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService(HttpClient client, ApiKeyProvider apiKeyProvider)
        {
            Client = client;
            Client.BaseAddress = new Uri(UriPath.BaseUri);
            Client.DefaultRequestHeaders.Accept.Add(new
                MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(ApiKeySettings.AuthenticationScheme, apiKeyProvider.GetApiKey());
        }

        public string GetContent(string requestUri)
        {
            HttpResponseMessage response;
            try
            {
                response = Client.GetAsync(requestUri).Result;
            }
            catch (AggregateException exception) when (exception.InnerException != null)
            {
                throw new HttpRequestException($"{ExceptionMessage.ApiUnreachable}{exception.InnerException.Message}", exception.InnerException);
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{(int)response.StatusCode} {requestUri}");
                    throw new HttpRequestException(DescribeFailure(response.StatusCode), null, response.StatusCode);
                }

                return response.Content.ReadAsStringAsync().Result;
            }
        }

        private static string DescribeFailure(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.Unauthorized:
                    return ExceptionMessage.ApiKeyRejected;
                case HttpStatusCode.TooManyRequests:
                    return ExceptionMessage.ApiRateLimited;
                default:
                    return $"{ExceptionMessage.ApiRequestFailed}{(int)statusCode} {statusCode}.";
            }
        }
    }
}
