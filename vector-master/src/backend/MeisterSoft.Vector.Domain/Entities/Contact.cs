using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Contact : Entity
    {
        public Guid CounterpartyId { get; private set; }
        public Counterparty Counterparty { get; private set; }

        public string FullName { get; private set; }

        public string Position { get; private set; }

        public string WorkPhone { get; private set; }

        public string MobilePhone { get; private set; }

        public string Email { get; private set; }

        private Contact()
        {

        }

        public Contact(
            Counterparty counterparty,
            string fullName,
            string position,
            string workPhone,
            string mobilePhone,
            string email)
        {
            SetCounterparty(counterparty);
            SetFullName(fullName);
            SetPosition(position);
            SetMobilePhone(mobilePhone);
            SetWorkPhone(workPhone);
            SetEmail(email);
        }

        public void SetCounterparty(Counterparty counterparty)
        {
            DomainAsserts.NotNull(counterparty);

            CounterpartyId = counterparty.Id;
        }

        public void SetFullName(string fullName)
        {
            DomainAsserts.NotNull(fullName);

            FullName = fullName;
        }

        public void SetPosition(string position)
        {
            Position = position;
        }

        public void SetWorkPhone(string workPhone)
        {
            WorkPhone = workPhone;
        }

        public void SetMobilePhone(string mobilePhone)
        {
            MobilePhone = mobilePhone;
        }

        public void SetEmail(string email)
        {
            Email = email;
        }

        //todo: когда будет свзязь с проектами проверять наличие связи у удалять только если её нет!
        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
