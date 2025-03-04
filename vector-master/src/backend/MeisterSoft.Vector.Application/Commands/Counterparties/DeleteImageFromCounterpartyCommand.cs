using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Counterparties
{
    public sealed class DeleteImageFromCounterpartyCommand
    {
        private readonly IImagesClient _imagesClient;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteImageFromCounterpartyCommand(
            IImagesClient imagesClient,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _imagesClient = imagesClient;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid counterpartyId)
        {
            var counterparty = await _getByIdQuery.ExecuteAsync<Counterparty>(counterpartyId);

            if (counterparty == null)
                throw new EntityNotFoundException<Counterparty>(counterpartyId);

            //todo: добавить метод в сервис и клиент и раскомментировать
            //await _imagesClient.Delete(projectId);

            counterparty.UnsetHasImage();

            await _updateCommand.ExecuteAsync(counterparty);
        }
    }
}
