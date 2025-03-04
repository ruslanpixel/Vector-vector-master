using MeisterSoft.Vector.Domain.Events.Base;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Base
{
    public interface IDomainEventHandler<TDomainEvent> where TDomainEvent : DomainEvent
    {
        Task Handle(TDomainEvent domainEvent);
    }
}
