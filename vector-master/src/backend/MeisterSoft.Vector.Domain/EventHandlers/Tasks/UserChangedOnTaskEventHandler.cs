using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Serilog;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    public sealed class UserChangedOnTaskEventHandler : IDomainEventHandler<UserChangedOnTaskEvent>
    {
        private readonly IMarkTasksRepository _markTasksRepository;
        private readonly IMarkTasksHistoryRepository _markTasksHistoryRepository;

        public UserChangedOnTaskEventHandler(
            IMarkTasksRepository markTasksRepository,
            IMarkTasksHistoryRepository markTasksHistoryRepository)
        {
            _markTasksRepository = markTasksRepository;
            _markTasksHistoryRepository = markTasksHistoryRepository;
        }

        public async Task Handle(UserChangedOnTaskEvent domainEvent)
        {
            if (await _markTasksRepository.MarkTaskExists(domainEvent.MarkTaskId) == false)
            {
                Log.Warning($"MarkTask with id='{domainEvent.MarkTaskId.ToString()}' not found");
                return;
            }

            var taskHistoryItemData = new UserChangedOnTaskHistoryItemData(
                oldPerformerId: domainEvent.OldPerformerId,
                newPerformerId: domainEvent.NewPerformerId,
                oldUserTaskId: domainEvent.OldUserTaskId,
                newUserTaskId: domainEvent.NewUserTaskId);

            var markTaskHistoryItem = new TaskHistoryItem(
                domainEvent.MarkTaskId,
                domainEvent.Date,
                taskHistoryItemData,
                createdById: domainEvent.UserId);

            await _markTasksHistoryRepository.AddMarkTaskHistoryItem(markTaskHistoryItem);
        }
    }
}
