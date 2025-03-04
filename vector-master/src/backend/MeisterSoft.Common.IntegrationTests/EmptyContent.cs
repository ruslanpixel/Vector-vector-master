using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Text;

namespace MeisterSoft.Common.IntegrationTests
{
    public class EmptyContent : StringContent
    {
        public EmptyContent() : base(string.Empty, Encoding.UTF8, MediaTypeNames.Application.Json)
        {

        }
    }
}
