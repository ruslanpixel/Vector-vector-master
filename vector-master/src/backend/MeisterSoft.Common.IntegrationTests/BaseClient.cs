using System.Threading.Tasks;

namespace MeisterSoft.Common.IntegrationTests
{
    public abstract class BaseClient
    {
        private static readonly string _basePrefix = "api";

        protected readonly string _prefix;

        protected readonly HttpClientFacade _client;

        protected BaseClient(HttpClientFacade client, string prefix)
        {
            _client = client;
            _prefix = _basePrefix + "/" + prefix.Trim('/');
        }

        protected async Task<Response> Get(string relativeUrl)
        {
            var response = await _client.GetAsync(GetFullRelativeUrl(relativeUrl));

            return await Response.CreateResponse(response);
        }

        protected async Task<Response<TValue>> Get<TValue>(string relativeUrl)
        {
            var response = await _client.GetAsync(GetFullRelativeUrl(relativeUrl));

            return await Response.CreateValueResponse<TValue>(response);
        }

        protected async Task<Response<TValue>> Post<TValue>(string relativeUrl, object payloadToJson)
        {
            var response = await _client.PostAsync(GetFullRelativeUrl(relativeUrl), new JsonContent(payloadToJson));

            return await Response.CreateValueResponse<TValue>(response);
        }

        protected async Task<Response> Post(string relativeUrl, object payloadToJson)
        {
            var response = await _client.PostAsync(GetFullRelativeUrl(relativeUrl), new JsonContent(payloadToJson));

            return await Response.CreateResponse(response);
        }

        protected async Task<Response> Post(string relativeUrl)
        {
            var response = await _client.PostAsync(GetFullRelativeUrl(relativeUrl), new EmptyContent());

            return await Response.CreateResponse(response);
        }

        protected async Task<Response<TValue>> Post<TValue>(string relativeUrl)
        {
            var response = await _client.PostAsync(GetFullRelativeUrl(relativeUrl), new EmptyContent());

            return await Response.CreateValueResponse<TValue>(response);
        }

        protected async Task<Response> Put(string relativeUrl, object payloadToJson)
        {
            var response = await _client.PutAsync(GetFullRelativeUrl(relativeUrl), new JsonContent(payloadToJson));

            return await Response.CreateResponse(response);
        }

        protected async Task<Response> Delete(string relativeUrl)
        {
            var response = await _client.DeleteAsync(GetFullRelativeUrl(relativeUrl));

            return await Response.CreateResponse(response);
        }

        private string GetFullRelativeUrl(string relativeUrl)
        {
            var trimmedRelativeUrl = relativeUrl.TrimStart('/');

            return $"{_prefix}/{trimmedRelativeUrl}";
        }
    }
}
