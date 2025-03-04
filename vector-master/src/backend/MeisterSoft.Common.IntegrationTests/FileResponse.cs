using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace MeisterSoft.Common.IntegrationTests
{
    public class FileResponse : StreamResponse
    {
        public string GetMd5Hash() => Mdb5Helper.CalculateMd5CheckSum(Stream);

        public FileResponse(Stream stream, string content, HttpStatusCode code) : base(stream, content, code)
        {

        }
    }
}
