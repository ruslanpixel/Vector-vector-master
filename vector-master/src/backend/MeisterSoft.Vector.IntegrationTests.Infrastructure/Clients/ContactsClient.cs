using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Contacts;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class ContactsClient : BaseClient
    {
        public ContactsClient(HttpClientFacade client) : base(client, "contacts")
        {

        }

        public async Task<Response<ContactModel[]>> GetAllContacts()
        {
            return await Get<ContactModel[]>($"");
        }

        public async Task<Response<ContactModel>> GetContactById(Guid contactId)
        {
            return await Get<ContactModel>($"{contactId}");
        }

        public async Task<Response<ContactModel>> CreateContact(CreateContactModel createContactModel)
        {
            return await Post<ContactModel>($"", createContactModel);
        }

        public async Task<Response> UpdateContact(Guid contactId, UpdateContactModel updateContactModel)
        {
            return await Put($"{contactId}", updateContactModel);
        }

        public async Task<Response> DeleteContact(Guid contactId)
        {
            return await Delete($"{contactId}");
        }
    }
}
