using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Contacts
{
    [Obfuscation(Exclude = true)]
    public class ContactModel
    {
        public Guid Id { get; set; }

        public Guid CounterpartyId { get; set; }

        public string FullName { get; set; }

        public string Position { get; set; }

        public string WorkPhone { get; set; }

        public string MobilePhone { get; set; }

        public string Email { get; set; }

        public ContactModel()
        {

        }

        public ContactModel(Contact contact)
        {
            Id = contact.Id;
            CounterpartyId = contact.Id;
            FullName = contact.FullName;
            Position = contact.Position;
            WorkPhone = contact.WorkPhone;
            MobilePhone = contact.MobilePhone;
            CounterpartyId = contact.CounterpartyId;
            Email = contact.Email;
        }
    }
}
