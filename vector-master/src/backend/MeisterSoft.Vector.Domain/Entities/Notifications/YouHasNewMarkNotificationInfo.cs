using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class YouHasNewMarkNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YouHasNewMark;

        public Guid WhoCreatedMarkUserId { get; private set; }

        public Guid StageMarkId { get; private set; }

        private YouHasNewMarkNotificationInfo()
        {

        }

        public YouHasNewMarkNotificationInfo(Guid whoCreatedMarkUserId, Guid stageMarkId)
        {
            WhoCreatedMarkUserId = whoCreatedMarkUserId;
            StageMarkId = stageMarkId;
        }
    }
}
