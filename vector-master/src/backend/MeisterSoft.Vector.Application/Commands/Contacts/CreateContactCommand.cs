using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Application.Queries.Counterparties;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Contacts
{
    public class CreateContactCommand
    {
        private readonly IGetCounterpartyEntityByIdQuery _getCounterpartyEntityByIdQuery;
        private readonly ICreateCommand _createCommand;

        public CreateContactCommand(
            IGetCounterpartyEntityByIdQuery getCounterpartyEntityByIdQuery, 
            ICreateCommand createCommand)
        {
            _getCounterpartyEntityByIdQuery = getCounterpartyEntityByIdQuery;
            _createCommand = createCommand;
        }

        public async Task<ContactModel> ExecuteAsync(CreateContactModel createContactModel)
        {
            Guid counterpartyId = createContactModel.CounterpartyId.GetValueOrDefault();

            var counterparty = await _getCounterpartyEntityByIdQuery.ExecuteAsync(counterpartyId);

            if (counterparty == null)
                throw new EntityNotFoundException<Counterparty>(counterpartyId);
            
            Contact contact = new Contact(
                counterparty: counterparty,
                fullName: createContactModel.FullName,
                position: createContactModel.Position,
                workPhone: createContactModel.WorkPhone,
                mobilePhone: createContactModel.MobilePhone,
                email: createContactModel.Email);

            await _createCommand.ExecuteAsync(contact);

            return new ContactModel(contact);
        }
    }
}
