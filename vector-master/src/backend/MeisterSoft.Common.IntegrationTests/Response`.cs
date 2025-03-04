using System.Net;

namespace MeisterSoft.Common.IntegrationTests
{
    public class Response<T> : Response
    {
        public Response(T value, string content, HttpStatusCode code) : base(content, code)
        {
            Value = value;
        }

        public T Value { get; }
    }
}
