using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class TargetUser : Entity
    {
        public Guid UserId { get; private set; }

        public Guid NotificationId { get; private set; }
        public Notification Notification { get; private set; }

        private TargetUser()
        {

        }

        public TargetUser(Notification notification, Guid targetUserId)
        {
            if (notification == null)
                throw new ArgumentNullException(nameof(notification));

            NotificationId = notification.Id;
            Notification = notification;

            UserId = targetUserId;
        }
    }
}
