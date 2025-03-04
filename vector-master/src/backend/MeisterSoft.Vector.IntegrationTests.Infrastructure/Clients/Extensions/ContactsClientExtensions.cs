using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Contacts;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class ContactsClientExtensions
    {
        public static async Task<Response<ContactModel>> CreateContact(this ContactsClient contactsClient,
            Guid counterpartyId)
        {
            var contactToCreate = ModelFactory.Create<CreateContactModel>();

            contactToCreate.CounterpartyId = counterpartyId;

            return await contactsClient.CreateContact(contactToCreate);
        }

        public static async Task<Response> DeleteContact(this ContactsClient contactsClient,
            ContactModel contactModel)
        {
            return await contactsClient.DeleteContact(contactModel.Id);
        }

        public static async Task<Response<ContactModel>> GetContactById(this ContactsClient contactsClient,
            ContactModel contactModel)
        {
            return await contactsClient.GetContactById(contactModel.Id);
        }
    }
}
