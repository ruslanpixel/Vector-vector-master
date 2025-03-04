using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace MeisterSoft.Common.IntegrationTests
{
    public static class Mdb5Helper
    {
        public static string CalculateMd5CheckSum(Stream stream)
        {
            using (var md5 = MD5.Create())
            {
                using (stream)
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }
    }
}
