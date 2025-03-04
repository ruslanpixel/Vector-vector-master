using MeisterSoft.Vector.Domain.Entities.Notifications;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public interface IEmailNotificationPublisher
    {
        Task PublishEmailNotification(Notification notification);
    }
}