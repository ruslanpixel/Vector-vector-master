using System;

namespace MeisterSoft.Vector.Infrastructure.Minio
{
    public class MinioClientException : Exception
    {
        public MinioClientException(string message) : base(message)
        {

        }
    }
}
