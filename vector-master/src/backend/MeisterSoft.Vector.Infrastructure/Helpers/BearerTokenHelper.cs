using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MeisterSoft.Vector.Infrastructure.Helpers
{
    public class BearerTokenHelper
    {
        //todo: избавиться от этого легаси
        public string Extract(HttpContext httpContext)
        {
            if (httpContext == null) //может вызаваться в Main
                return null;

            string bearerToken = httpContext.Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (bearerToken == null)
            {
                return null;
            }

            string token = bearerToken.Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            return token;
        }
    }
}
