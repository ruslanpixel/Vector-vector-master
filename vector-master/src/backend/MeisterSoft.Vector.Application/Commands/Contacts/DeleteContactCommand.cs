using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Contacts
{
    public class DeleteContactCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteContactCommand(IGetByIdQuery getByIdQuery, IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid contactId)
        {
            var contact = await _getByIdQuery.ExecuteAsync<Contact>(contactId);

            if (contact == null)
                throw new EntityNotFoundException<Contact>(contactId);

            contact.Delete();

            await _updateCommand.ExecuteAsync(contact);
        }
    }
}
