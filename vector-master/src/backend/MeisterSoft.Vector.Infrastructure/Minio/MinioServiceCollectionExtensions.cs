using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace MeisterSoft.Vector.Infrastructure.Minio
{
    public static class MinioServiceCollectionExtensions
    {
        public static void AddMinioClient(this IServiceCollection services, Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            if (env.IsEnvironment("Testing"))
                return;

            string bucketName = Environment.GetEnvironmentVariable("API_MINIO_BUCKET_NAME");
            string url = Environment.GetEnvironmentVariable("API_MINIO_URL");
            string accessKey = Environment.GetEnvironmentVariable("API_MINIO_ACCESS_KEY");
            string secretKey = Environment.GetEnvironmentVariable("API_MINIO_SECRET_KEY");

            var clientConfig = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.USEast1,
                ServiceURL = url,
                ForcePathStyle = true,
                Timeout = TimeSpan.FromHours(6)
            };

            List<S3Bucket> listBuckets;
            AmazonS3Client client;

            try
            {
                client = new AmazonS3Client(accessKey, secretKey, clientConfig);
                listBuckets = client.ListBucketsAsync().Result.Buckets;
            }
            catch (HttpRequestException)
            {
                Log.Error("AWSS3 Service is down! this Service may not work correctly!");
                throw;
            }
            catch (AmazonS3Exception)
            {
                Log.Error("AWSS3 Service invalid credentials!");
                throw;
            }

            if (listBuckets.All(t => t.BucketName != bucketName))
            {
                var response = client.PutBucketAsync(bucketName).Result;
                if (response.HttpStatusCode != HttpStatusCode.OK)
                    throw new AmazonS3Exception($"Error while creating bucket {bucketName}");
            }

            var minioClient = new MinioClient(client, bucketName);

            services.AddSingleton<IMinioClient>(minioClient);
        }
    }
}
