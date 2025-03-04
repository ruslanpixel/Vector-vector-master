using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class TaskAssingedToYouChangedStatusNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.TaskAssingedToYouChangedStatus;

        public Guid TaskId { get; private set; }

        public Guid UserTaskId { get; private set; }

        public Guid UserId { get; private set; }

        public UserTaskStatus OldStatus { get; private set; }

        public UserTaskStatus NewStatus { get; private set; }

        private TaskAssingedToYouChangedStatusNotificationInfo()
        {

        }

        public TaskAssingedToYouChangedStatusNotificationInfo(
            Guid taskId, 
            Guid userTaskId, 
            Guid userId, 
            UserTaskStatus oldStatus, 
            UserTaskStatus newStatus)
        {
            TaskId = taskId;
            UserTaskId = userTaskId;
            UserId = userId;
            OldStatus = oldStatus;
            NewStatus = newStatus;
        }
    }
}
