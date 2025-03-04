using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers
{
    public sealed class RelationsToDocumentsDeletedEventHandler : IDomainEventHandler<RelationsToDocumentsDeletedEvent>
    {
        public RelationsToDocumentsDeletedEventHandler()
        {

        }

        public async Task Handle(RelationsToDocumentsDeletedEvent domainEvent)
        {
            //todo: удалять документы из базы и из minio на которые нету больше ссылок

            await Task.CompletedTask;
        }
    }
}
