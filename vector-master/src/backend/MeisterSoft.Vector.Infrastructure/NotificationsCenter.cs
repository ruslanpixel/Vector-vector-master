using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Infrastructure.Mails;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class NotificationsCenter : INotificationsCenter
    {
        private readonly IEmailNotificationPublisher _emailNotificationPublisher;

        public NotificationsCenter(IEmailNotificationPublisher emailNotificationPublisher)
        {
            _emailNotificationPublisher = emailNotificationPublisher;
        }

        public async Task CreateNotification(NotificationInfo info, IEnumerable<Guid> targetUserIds, DateTimeOffset date)
        {
            if (info is null)
                throw new ArgumentNullException(nameof(info));

            if (targetUserIds is null)
                throw new ArgumentNullException(nameof(targetUserIds));

            var notification = new Notification(info, targetUserIds, date);

            await _emailNotificationPublisher.PublishEmailNotification(notification);

            // Добавить нотификацию в базу
            // Публиковать в signalR
        }
    }
}
