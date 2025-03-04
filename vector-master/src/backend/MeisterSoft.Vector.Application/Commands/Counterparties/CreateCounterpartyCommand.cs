using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Commands.Counterparties
{
    public class CreateCounterpartyCommand
    {
        private readonly ICreateCommand _createCommand;

        public CreateCounterpartyCommand(ICreateCommand createCommand)
        {
            _createCommand = createCommand;
        }

        public async Task<CounterpartyModel> ExecuteAsync(CreateCounterpartyModel createCounterpartyModel)
        {
            LegalStatus legalStatus = createCounterpartyModel.LegalStatus;
            string fullName = createCounterpartyModel.FullName;
            string description = createCounterpartyModel.Description;
            string taxpayerNumber = createCounterpartyModel.TaxpayerNumber;
            string industrialEnterprisesClassifier = createCounterpartyModel.IndustrialEnterprisesClassifier;

            Counterparty counterparty = new Counterparty(
                id: Guid.NewGuid(),
                legalStatus: legalStatus,
                fullName: fullName,
                description: description,
                taxpayerNumber: taxpayerNumber,
                industrialEnterprisesClassifier: industrialEnterprisesClassifier,
                isDeleted: false);

            await _createCommand.ExecuteAsync(counterparty);

            return new CounterpartyModel(counterparty);
        }
    }
}
