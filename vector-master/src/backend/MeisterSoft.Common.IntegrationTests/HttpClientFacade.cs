using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace MeisterSoft.Common.IntegrationTests
{
    public class HttpClientFacade
    {
        protected readonly HttpClient _client;
        private readonly ITestLogger _testLogger;
        private readonly ActIndicator _actIndicator;

        public HttpClientFacade(HttpClient client, ITestLogger testLogger, ActIndicator actIndicator)
        {
            _client = client;
            _testLogger = testLogger;
            _actIndicator = actIndicator;
        }

        public async Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            var response = await _client.GetAsync(requestUri);

            return await WriteAndReturn(response);
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
        {
            var response = await _client.PostAsync(requestUri, content);

            return await WriteAndReturn(response);
        }

        public async Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content)
        {
            var response = await _client.PutAsync(requestUri, content);

            return await WriteAndReturn(response);
        }

        public void AddOrReplaceHeader(string header, string value)
        {
            _client.DefaultRequestHeaders.Remove(header);
            _client.DefaultRequestHeaders.Add(header, value);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
        {
            var response = await _client.DeleteAsync(requestUri);

            return await WriteAndReturn(response);
        }

        private async Task<HttpResponseMessage> WriteAndReturn(HttpResponseMessage response)
        {
            string message = $"{(int)response.StatusCode} [{response.RequestMessage.Method}] {response.RequestMessage.RequestUri}";

            if (_testLogger != null)
            {
                _testLogger.WriteLine(message);

                if (response.IsSuccessStatusCode == false)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var dynamicContent = JsonConvert.DeserializeObject<dynamic>(content);
                        var exceptionKey = dynamicContent.message;

                        if (string.IsNullOrWhiteSpace(exceptionKey.ToString()))
                            exceptionKey = content;

                        _testLogger.WriteLine($"    Response error message: {exceptionKey}");
                    }
                    catch
                    {
                        _testLogger.WriteLine($"    Cannot read/deserialize response message!");
                    }
                }
            }

            await CheckSuccessfulArrange(response);

            return response;
        }

        private async Task CheckSuccessfulArrange(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode == false && _actIndicator.IsArrange())
                throw new ApplicationException(
                    $"Not success status code ({(int)response.StatusCode}) before act started. " +
                    $"Body: {await response.Content.ReadAsStringAsync()}");
        }
    }
}
