using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public sealed class Notification : Entity
    {
        public bool IsRead { get; private set; }

        public NotificationType Type { get; private set; }

        public JObject Info { get; private set; }

        public DateTimeOffset Date { get; private set; }

        public ICollection<TargetUser> TargetUsers { get; private set; }

        private Notification()
        {

        }

        public Notification(
            NotificationInfo notificationInfo,
            IEnumerable<Guid> targetUserIds,
            DateTimeOffset date)
        {
            if (notificationInfo == null)
                throw new ArgumentNullException(nameof(notificationInfo));

            if (targetUserIds == null)
                throw new ArgumentNullException(nameof(targetUserIds));

            Type = notificationInfo.Type;
            Info = JObject.FromObject(notificationInfo);
            IsRead = false;
            Date = date;

            TargetUsers = new List<TargetUser>();
            foreach (var targetUserId in targetUserIds)
            {
                var targetUser = new TargetUser(this, targetUserId);
                TargetUsers.Add(targetUser);
            }
        }

        public void SetIsRead(bool isRead)
        {
            IsRead = isRead;
        }

        //todo: нужен ли?
        public TNotificationInfo GetInfo<TNotificationInfo>() where TNotificationInfo : NotificationInfo
        {
            return Info.ToObject<TNotificationInfo>();
        }
    }
}
