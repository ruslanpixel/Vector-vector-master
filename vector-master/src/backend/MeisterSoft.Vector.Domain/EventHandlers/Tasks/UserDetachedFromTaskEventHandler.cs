using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Services;
using Serilog;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    public sealed class UserDetachedFromTaskEventHandler : IDomainEventHandler<UserDetachedFromTaskEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;
        private readonly IMarkTasksRepository _markTasksRepository;
        private readonly IMarkTasksHistoryRepository _markTasksHistoryRepository;

        public UserDetachedFromTaskEventHandler(
            IPlanningReportUpdater planningReportUpdater,
            IMarkTasksRepository markTasksRepository,
            IMarkTasksHistoryRepository markTasksHistoryRepository)
        {
            _planningReportUpdater = planningReportUpdater;
            _markTasksRepository = markTasksRepository;
            _markTasksHistoryRepository = markTasksHistoryRepository;
        }

        public async Task Handle(UserDetachedFromTaskEvent domainEvent)
        {
            if (await _markTasksRepository.MarkTaskExists(domainEvent.MarkTaskId) == false)
            {
                Log.Warning($"MarkTask with id='{domainEvent.MarkTaskId.ToString()}' not found");
                return;
            }

            var taskHistoryItemData = new UserDetachedTaskHistoryItemData(
                oldPerformerId: domainEvent.OldPerformerId,
                userTaskId: domainEvent.UserTaskId);

            var markTaskHistoryItem = new TaskHistoryItem(
                domainEvent.MarkTaskId,
                domainEvent.Date,
                taskHistoryItemData,
                createdById: domainEvent.UserId);

            await _markTasksHistoryRepository.AddMarkTaskHistoryItem(markTaskHistoryItem);

            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
