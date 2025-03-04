using MeisterSoft.Common.Images.Client;
using MeisterSoft.Common.Images.Client.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public class ImagesClientMock : IImagesClient
    {
        private readonly Dictionary<Guid, (string, Stream)> keyValuePairs = new Dictionary<Guid, (string, Stream)>();

        public async Task<(string fileName, Stream stream)> Download(
            Guid imageId, int? width = null, int? height = null,
            ImageResizeOption? resizeOption = null, string backgroundColor = null)
        {
            if (keyValuePairs.TryGetValue(imageId, out (string, Stream) result) == false)
                throw new ImageNotFoundException();

            return await Task.FromResult(result);
        }

        public async Task Upload(Guid imageId, string fileName, Stream stream, string contentType)
        {
            if (keyValuePairs.ContainsKey(imageId))
                keyValuePairs.Remove(imageId);

            keyValuePairs.Add(imageId, (fileName, stream));

            await Task.CompletedTask;
        }
    }
}
