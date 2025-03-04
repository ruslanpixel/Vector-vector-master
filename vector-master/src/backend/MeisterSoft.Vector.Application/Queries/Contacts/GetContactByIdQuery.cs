using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Contacts
{
    public class GetContactByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetContactByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<ContactModel> ExecuteAsync(Guid contactId)
        {
            var contact = await _getByIdQuery.ExecuteAsync<Contact>(contactId);

            if (contact == null)
                throw new EntityNotFoundException<Contact>(contactId);

            return new ContactModel(contact);
        }
    }
}
