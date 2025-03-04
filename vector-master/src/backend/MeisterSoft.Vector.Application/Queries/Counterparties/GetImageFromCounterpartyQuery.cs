using MeisterSoft.Common.Images.Client;
using MeisterSoft.Common.Images.Client.Exceptions;
using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Counterparties
{
    public sealed class GetImageFromCounterpartyQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IImagesClient _imagesClient;

        public GetImageFromCounterpartyQuery(
            IGetByIdQuery getByIdQuery,
            IImagesClient imagesClient)
        {
            _getByIdQuery = getByIdQuery;
            _imagesClient = imagesClient;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid counterpartyId,
          ImageSizeQueryModel imageSizeQueryModel,
          ImageResizeOptionsQueryModel imageResizeOptionsQueryModel)
        {
            var counterparty = await _getByIdQuery.ExecuteAsync<Counterparty>(counterpartyId);

            if (counterparty == null)
                throw new EntityNotFoundException<Counterparty>(counterpartyId);

            if (counterparty.HasImage == false)
                throw new ImageNotSetException<Counterparty>(counterpartyId);

            ImageResizeOption resizeOption = default;
            if (imageResizeOptionsQueryModel.ResizeOption != null &&
                Enum.TryParse(imageResizeOptionsQueryModel.ResizeOption, out resizeOption) == false)
                throw new BadRequestException("Incorrect ResizeOption");

            string backgroundColor = imageResizeOptionsQueryModel.BackgroundColor;

            try
            {
                return await _imagesClient.Download(counterpartyId, imageSizeQueryModel.Width, 
                    imageSizeQueryModel.Height, resizeOption, backgroundColor);
            }
            catch (ImageNotFoundException)
            {
                Log.Warning("Counterparty has image, but ImagesClient returned not found");
                throw new ImageNotSetException<Counterparty>(counterpartyId);
            }
        }
    }
}
