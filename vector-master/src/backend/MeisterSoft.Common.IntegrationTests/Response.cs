using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;

namespace MeisterSoft.Common.IntegrationTests
{
    public class Response
    {
        public string Content { get; }

        public HttpStatusCode Code { get; }

        public Response(string content, HttpStatusCode code)
        {
            Content = content;
            Code = code;
        }

        public static async Task<Response> CreateResponse(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();

            return new Response(content, response.StatusCode);
        }

        public static async Task<Response<TValue>> CreateValueResponse<TValue>(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            TValue value = DeserializeObject<TValue>(content);

            return new Response<TValue>(value, content, response.StatusCode);
        }

        public static async Task<FileResponse> CreateFileResponse(HttpResponseMessage response)
        {
            var stream = await response.Content.ReadAsStreamAsync();
            var content = await response.Content.ReadAsStringAsync();
           
            return new FileResponse(stream, content, response.StatusCode);
        }

        private static T DeserializeObject<T>(string content)
        {
            T result = default(T);
            try
            {
                result = JsonConvert.DeserializeObject<T>(content);
            }
            catch (JsonException) { }

            return result;
        }
    }
}
