using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Net;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class ContactsTests : BaseSharedTests
    {
        public ContactsTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture) 
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        [Fact]
        public async void CreateContact_NormalModel_CheckModelAndCode()
        {
            // Arrange
            var contactToCreate = ModelFactory.Create<CreateContactModel>();
            contactToCreate.CounterpartyId = counterpartyId;

            // Act
            var response = await api.Contacts.CreateContact(counterpartyId);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(contactToCreate.FullName, response.Value.FullName);
            Assert.Equal(contactToCreate.MobilePhone, response.Value.MobilePhone);
            Assert.Equal(contactToCreate.WorkPhone, response.Value.WorkPhone);
            Assert.Equal(contactToCreate.Position, response.Value.Position);
            Assert.Equal(counterpartyId, response.Value.CounterpartyId);
        }

        [Fact]
        public async void GetContactById_AfterCreated_CheckModelAndCode()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            // Act
            var response = await api.Contacts.GetContactById(contact);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(contact.Id, response.Value.Id);
            Assert.Equal(contact.FullName, response.Value.FullName);
            Assert.Equal(contact.MobilePhone, response.Value.MobilePhone);
            Assert.Equal(contact.WorkPhone, response.Value.WorkPhone);
            Assert.Equal(contact.Position, response.Value.Position);
            Assert.Equal(counterpartyId, response.Value.CounterpartyId);
        }

        [Fact]
        public async void GetAllContacts_AfterCreated_CheckModelsAndCode()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            // Act
            var response = await api.Contacts.GetAllContacts();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            var contacts = response.Value;
            var recivedContact = contacts.First(c => c.Id == contact.Id);
            Assert.Equal(contact.FullName, recivedContact.FullName);
            Assert.Equal(contact.MobilePhone, recivedContact.MobilePhone);
            Assert.Equal(contact.WorkPhone, recivedContact.WorkPhone);
            Assert.Equal(contact.Position, recivedContact.Position);
            Assert.Equal(counterpartyId, recivedContact.CounterpartyId);
        }

        [Fact]
        public async void GetAllContacts_AfterDeleted_NotContains()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            await api.Contacts.DeleteContact(contact);

            // Act
            var response = await api.Contacts.GetAllContacts();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            var contacts = response.Value;
            Assert.DoesNotContain(contact.Id, contacts.Select(c=>c.Id));
        }

        [Fact]
        public async void GetContactById_AfterUpdated_CheckModelAndCode()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            var contactToUpdate = contact.ToUpdate();

            await api.Contacts.UpdateContact(contact.Id, contactToUpdate);

            // Act
            var response = await api.Contacts.GetContactById(contact.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(contact.Id, response.Value.Id);
            Assert.Equal(contactToUpdate.FullName, response.Value.FullName);
            Assert.Equal(contactToUpdate.MobilePhone, response.Value.MobilePhone);
            Assert.Equal(contactToUpdate.WorkPhone, response.Value.WorkPhone);
            Assert.Equal(contactToUpdate.Position, response.Value.Position);
            Assert.Equal(counterpartyId, response.Value.CounterpartyId);
        }

        [Fact]
        public async void UpdateContact_NormalModel_CheckCode()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            var contactToUpdate = contact.ToUpdate();

            // Act
            var response = await api.Contacts.UpdateContact(contact.Id, contactToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteContact_AfterCreated_CheckCode()
        {
            // Arrange
            var contact = await api.Contacts.CreateContact(counterpartyId).Value();

            // Act
            var response = await api.Contacts.DeleteContact(contact);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }
    }
}
