using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace MeisterSoft.Common.IntegrationTests
{
    public class StreamResponse : Response
    {
        public Stream Stream { get; }

        public StreamResponse(Stream stream, string content, HttpStatusCode code) : base(content, code)
        {
            stream.Seek(0, SeekOrigin.Begin);
            Stream = stream;
        }
    }
}
