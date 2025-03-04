using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using MeisterSoft.Common.Extensions;

namespace MeisterSoft.Vector.Infrastructure.Minio
{
    public class MinioClient : IMinioClient
    {
        private AmazonS3Client _client;
        private readonly string _bucketName;

        public MinioClient(AmazonS3Client client, string bucketName)
        {
            _client = client;
            _bucketName = bucketName;
        }

        public async Task<Stream> Get(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var request = new GetObjectRequest
            {
                BucketName = _bucketName,
                Key = key
            };

            var response = await _client.GetObjectAsync(request);

            if (response.HttpStatusCode.IsSuccessStatusCode() == false)
            {
                if (response.HttpStatusCode == HttpStatusCode.NotFound)
                    throw new MinioClientException("Object in minio with key='{key}' not found.");

                throw new MinioClientException("Put object error.");
            }

            return response.ResponseStream;
        }

        public async Task Put(string key, Stream stream)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var request = new PutObjectRequest
            {
                Key = key,
                BucketName = _bucketName,
                InputStream = stream
            };

            var response = await _client.PutObjectAsync(request);

            if (response.HttpStatusCode.IsSuccessStatusCode() == false)
                throw new MinioClientException("Put object error.");
        }

        public async Task Delete(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var request = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = key
            };

            var response = await _client.DeleteObjectAsync(request);

            if (response.HttpStatusCode.IsSuccessStatusCode() == false)
                throw new MinioClientException("Delete object error.");
        }

        public async Task Delete(string[] keys)
        {
            if (keys == null)
                throw new ArgumentNullException(nameof(keys));

            if (keys.Any(key => key == null))
                throw new ArgumentException(nameof(keys));

            var request = new DeleteObjectsRequest
            {
                BucketName = _bucketName,
                Objects = keys.Select(key => new KeyVersion { Key = key }).ToList()
            };

            var response = await _client.DeleteObjectsAsync(request);

            if (response.HttpStatusCode.IsSuccessStatusCode() == false)
                throw new MinioClientException("Delete object error.");
        }

        public async Task<bool> Exists(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var request = new GetObjectMetadataRequest
            {
                BucketName = _bucketName,
                Key = key
            };

            try
            {
                var response = await _client.GetObjectMetadataAsync(bucketName: _bucketName, key: key);

                if (response.HttpStatusCode.IsSuccessStatusCode() == false)
                {
                    if (response.HttpStatusCode == HttpStatusCode.NotFound)
                        return false;

                    throw new MinioClientException("Get head of object error.");
                }
            }
            catch (AmazonS3Exception e) when (e.ErrorCode == "NotFound")
            {
                return false;
            }
            return true;
        }
    }
}
