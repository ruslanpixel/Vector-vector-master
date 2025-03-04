using MeisterSoft.Vector.Domain.Events.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Domain.Entities.Base
{
    public abstract class Entity : IWithDomainEvents
    {
        private readonly List<DomainEvent> domainEvents = new List<DomainEvent>();

        [Key] // Убрать!
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CreatedById { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; }

        IEnumerable<DomainEvent> IWithDomainEvents.DomainEvents => domainEvents;

        protected void AddDomainEvent(DomainEvent domainEvent)
        {
            domainEvents.Add(domainEvent);
        }

        void IWithDomainEvents.Clear()
        {
            domainEvents.Clear();
        }
    }
}
