using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Serilog;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    public sealed class MarkTaskPeriodChangedEventHandler : IDomainEventHandler<MarkTaskPeriodChangedEvent>
    {
        private readonly IMarkTasksRepository _markTasksRepository;
        private readonly IMarkTasksHistoryRepository _markTasksHistoryRepository;

        public MarkTaskPeriodChangedEventHandler(
            IMarkTasksRepository markTasksRepository,
            IMarkTasksHistoryRepository markTasksHistoryRepository)
        {
            _markTasksRepository = markTasksRepository;
            _markTasksHistoryRepository = markTasksHistoryRepository;
        }

        public async Task Handle(MarkTaskPeriodChangedEvent domainEvent)
        {
            if (await _markTasksRepository.MarkTaskExists(domainEvent.MarkTaskId) == false)
            {
                Log.Warning($"MarkTask with id='{domainEvent.MarkTaskId.ToString()}' not found");
                return;
            }

            var taskHistoryItemData = new PeriodChangedTaskHistoryItemData(
                oldPeriod: domainEvent.OldPeriod,
                newPeriod: domainEvent.NewPeriod);

            var markTaskHistoryItem = new TaskHistoryItem(
                domainEvent.MarkTaskId,
                domainEvent.Date,
                taskHistoryItemData,
                createdById: domainEvent.UserId);

            await _markTasksHistoryRepository.AddMarkTaskHistoryItem(markTaskHistoryItem);
        }
    }
}
