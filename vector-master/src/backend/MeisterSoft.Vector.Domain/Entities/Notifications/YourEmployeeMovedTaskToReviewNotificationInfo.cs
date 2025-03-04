using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class YourEmployeeMovedTaskToReviewNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YourEmployeeMovedTaskToReview;

        public Guid TaskId { get; private set; }

        public Guid UserTaskId { get; private set; }

        public Guid UserId { get; private set; }

        private YourEmployeeMovedTaskToReviewNotificationInfo()
        {

        }

        public YourEmployeeMovedTaskToReviewNotificationInfo(Guid taskId, Guid userTaskId, Guid userId)
        {
            TaskId = taskId;
            UserTaskId = userTaskId;
            UserId = userId;
        }
    }
}
