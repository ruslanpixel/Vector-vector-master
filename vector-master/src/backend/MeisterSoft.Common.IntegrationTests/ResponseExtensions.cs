using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Common.IntegrationTests
{
    public static class ResponseExtensions
    {
        private const string IdPropertyName = "Id";

        public static async Task<TValue> Value<TValue>(this Task<Response<TValue>> response) 
        {
            return (await response).Value;
        }

        public static async Task<Guid> Id<TValue>(this Task<Response<TValue>> response) where TValue : class
        {
            return (await response).Value.GetPropertyValue<Guid>(IdPropertyName);
        }

        public static async Task<string> Content<TResponse>(this Task<TResponse> response) where TResponse : Response
        {
            return (await response).Content;
        }
    }
}
