using MeisterSoft.Vector.Domain.Entities.Notifications;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure
{
    public interface INotificationsCenter
    {
        Task CreateNotification(NotificationInfo info, IEnumerable<Guid> targetUserIds, DateTimeOffset date);
    }
}
