using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Counterparties
{
    public sealed class SetImageToCounterpartyCommand
    {
        private readonly IImagesClient _imagesClient;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public SetImageToCounterpartyCommand(
            IImagesClient imagesClient,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _imagesClient = imagesClient;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid counterpartyId, IFormFile file)
        {
            var counterparty = await _getByIdQuery.ExecuteAsync<Counterparty>(counterpartyId);

            if (counterparty == null)
                throw new EntityNotFoundException<Counterparty>(counterpartyId);

            await _imagesClient.Upload(counterpartyId, file.FileName, file.OpenReadStream(), file.ContentType);

            counterparty.SetHasImage();

            await _updateCommand.ExecuteAsync(counterparty);
        }
    }
}
