using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class YourEmployeePausedTaskNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YourEmployeePausedTask;

        public Guid TaskId { get; private set; }

        public Guid UserTaskId { get; private set; }

        public Guid UserId { get; private set; }

        public string Message { get; private set; }

        private YourEmployeePausedTaskNotificationInfo()
        {

        }

        public YourEmployeePausedTaskNotificationInfo(Guid taskId, Guid userTaskId, Guid userId, string message)
        {
            TaskId = taskId;
            UserTaskId = userTaskId;
            UserId = userId;
            Message = message;
        }
    }
}
