using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class YouHasTaskToReviewNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YouHasTaskToReview;

        public Guid TaskId { get; private set; }

        public Guid IterationId { get; private set; }

        public CheckListRole CheckingRole { get; private set; }

        private YouHasTaskToReviewNotificationInfo()
        {

        }

        public YouHasTaskToReviewNotificationInfo(Guid taskId, Guid iterationId, CheckListRole checkingRole)
        {
            TaskId = taskId;
            IterationId = iterationId;
            CheckingRole = checkingRole;
        }
    }
}
