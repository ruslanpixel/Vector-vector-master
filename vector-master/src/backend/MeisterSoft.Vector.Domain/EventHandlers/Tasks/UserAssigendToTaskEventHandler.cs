using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    //todo: убрать после мёржа Notifications использовать только UserAttachedToTaskEventHandler
    public sealed class UserAssigendToTaskEventHandler : IDomainEventHandler<UserAssigendToTaskEvent>
    {
        private readonly INotificationsCenter _notificationsCenter;

        public UserAssigendToTaskEventHandler(INotificationsCenter notificationsCenter)
        {
            _notificationsCenter = notificationsCenter;
        }

        public async Task Handle(UserAssigendToTaskEvent domainEvent)
        {
            var info = new YouHasNewTaskNotificationInfo(
                whoAssignedUserId: domainEvent.WhoAssignedUserId,
                taskId: domainEvent.TaskId);
            var targetUserIds = new Guid[] { domainEvent.UserId };

            await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
        }
    }
}
