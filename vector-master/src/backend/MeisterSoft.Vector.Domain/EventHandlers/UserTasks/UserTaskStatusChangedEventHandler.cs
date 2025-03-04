using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.UserTasks;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Services;
using Serilog;

namespace MeisterSoft.Vector.Domain.EventHandlers.UserTasks
{
    public sealed class UserTaskStatusChangedEventHandler : IDomainEventHandler<UserTaskStatusChangedEvent>
    {
        private readonly INotificationsCenter _notificationsCenter;
        private readonly IMarkTasksHistoryRepository _markTasksHistoryRepository;
        private readonly IPlanningReportUpdater _planningReportUpdater;
        private readonly IMarkTasksRepository _markTasksRepository;

        public UserTaskStatusChangedEventHandler(
            INotificationsCenter notificationsCenter,
            IMarkTasksHistoryRepository markTasksHistoryRepository,
            IPlanningReportUpdater planningReportUpdater,
            IMarkTasksRepository markTasksRepository)
        {
            _notificationsCenter = notificationsCenter;
            _markTasksHistoryRepository = markTasksHistoryRepository;
            _markTasksRepository = markTasksRepository;
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(UserTaskStatusChangedEvent domainEvent)
        {
            if (await _markTasksRepository.MarkTaskExists(domainEvent.MarkTaskId) == false)
            {
                Log.Warning($"MarkTask with id='{domainEvent.MarkTaskId.ToString()}' not found");
                return;
            }

            if (domainEvent.OldStatus == UserTaskStatus.InReview && domainEvent.NewStatus == UserTaskStatus.Done ||
                domainEvent.OldStatus == UserTaskStatus.InReview && domainEvent.NewStatus == UserTaskStatus.Decline)
            {
                var info = new TaskAssingedToYouChangedStatusNotificationInfo(
                    taskId: domainEvent.MarkTaskId,
                    userTaskId: domainEvent.UserTaskId,
                    userId: domainEvent.PerformerId,
                    oldStatus: domainEvent.OldStatus,
                    newStatus: domainEvent.NewStatus);

                IEnumerable<Guid> targetUserIds = new Guid[] { domainEvent.UserId };

                await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
            }

            if (domainEvent.OldStatus == UserTaskStatus.InProgress && domainEvent.NewStatus == UserTaskStatus.InReview)
            {
                var info = new YourEmployeeMovedTaskToReviewNotificationInfo(
                    taskId: domainEvent.MarkTaskId,
                    userTaskId: domainEvent.UserTaskId,
                    userId: domainEvent.UserId);

                var targetUserIds = await _markTasksRepository.GetTeamleadersByMarkTask(domainEvent.MarkTaskId);

                await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
            }

            if (domainEvent.OldStatus == UserTaskStatus.InProgress && domainEvent.NewStatus == UserTaskStatus.Paused
                && domainEvent.IsAutoChange == false)
            {
                var info = new YourEmployeePausedTaskNotificationInfo(
                    taskId: domainEvent.MarkTaskId,
                    userTaskId: domainEvent.UserTaskId,
                    userId: domainEvent.PerformerId,
                    message: domainEvent.Message);

                var targetUserIds = await _markTasksRepository.GetTeamleadersByMarkTask(domainEvent.MarkTaskId);

                await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
            }

            if (IsUserDetachedStatusTransmission(domainEvent) == false)
            {
                var taskHistoryItemData = new UserTaskStatusChangedTaskHistoryItemData(
                    oldStatus: domainEvent.OldStatus,
                    newStatus: domainEvent.NewStatus,
                    message: domainEvent.Message,
                    isAutoChange: domainEvent.IsAutoChange,
                    performerId: domainEvent.PerformerId);

                var markTaskHistoryItem = new TaskHistoryItem(
                    domainEvent.MarkTaskId,
                    domainEvent.Date,
                    taskHistoryItemData,
                    createdById: domainEvent.UserId);

                await _markTasksHistoryRepository.AddMarkTaskHistoryItem(markTaskHistoryItem);
            }

            await _planningReportUpdater.UpdatePlanningReportAsync();
        }

        private bool IsUserDetachedStatusTransmission(UserTaskStatusChangedEvent domainEvent)
        {
            return domainEvent.OldStatus == UserTaskStatus.Paused && domainEvent.NewStatus == UserTaskStatus.Done;
        }
    }
}
