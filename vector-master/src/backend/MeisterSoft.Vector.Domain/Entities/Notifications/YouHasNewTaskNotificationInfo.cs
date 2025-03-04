using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class YouHasNewTaskNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YouHasNewTask;

        public Guid WhoAssignedUserId { get; }

        public Guid TaskId { get; }

        private YouHasNewTaskNotificationInfo()
        {

        }

        public YouHasNewTaskNotificationInfo(Guid whoAssignedUserId, Guid taskId)
        {
            WhoAssignedUserId = whoAssignedUserId;
            TaskId = taskId;
        }
    }
}
