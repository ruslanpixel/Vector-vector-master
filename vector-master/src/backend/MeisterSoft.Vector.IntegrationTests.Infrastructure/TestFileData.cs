using MeisterSoft.Common.IntegrationTests;
using System;
using System.IO;
using System.Net.Http;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public class TestFileData
    {
        public string FileName { get; }
        public string ContentType { get; }

        public TestFileData(string fileName)
        {
            FileName = fileName;
            ContentType = ExcelContentTypes.Xlsx;
        }

        public Stream GetStream()
        {
            return File.OpenRead($"./Files/{FileName}");
        }

        public HttpContent ToFileContent()
        {
            return new FileContent(FileName, ContentType, GetStream());
        }
    }
}
