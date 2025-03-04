using MeisterSoft.Vector.Domain.Events.Base;
using MeisterSoft.Vector.Application.Infrastructure;
using System.Collections.Generic;
using MeisterSoft.Vector.Domain.Infrastructure;

namespace MeisterSoft.Vector.Infrastructure
{
    public class DomainEventPublisher : IDomainEventPublisher, IDomainEventContainer
    {
        private readonly List<DomainEvent> domainEvents = new List<DomainEvent>();

        public IReadOnlyCollection<DomainEvent> Events => domainEvents;

        public void Publish<TDomainEvent>(TDomainEvent domainEvent) where TDomainEvent : DomainEvent
        {
            domainEvents.Add(domainEvent);
        }

        public void Publish<TDomainEvent>(IEnumerable<TDomainEvent> domainEvents) where TDomainEvent : DomainEvent
        {
            this.domainEvents.AddRange(domainEvents);
        }
    }
}
