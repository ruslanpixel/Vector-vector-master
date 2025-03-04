using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Contacts
{
    public class UpdateContactCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public UpdateContactCommand(IGetByIdQuery getByIdQuery, IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid contactId, UpdateContactModel updateContactModel)
        {
            var contact = await _getByIdQuery.ExecuteAsync<Contact>(contactId);

            if (contact == null)
                throw new EntityNotFoundException<Contact>(contactId);

            contact.SetFullName(updateContactModel.FullName);
            contact.SetPosition(updateContactModel.Position);
            contact.SetWorkPhone(updateContactModel.WorkPhone);
            contact.SetMobilePhone(updateContactModel.MobilePhone);
            contact.SetEmail(updateContactModel.Email);

            await _updateCommand.ExecuteAsync(contact);
        }
    }
}
