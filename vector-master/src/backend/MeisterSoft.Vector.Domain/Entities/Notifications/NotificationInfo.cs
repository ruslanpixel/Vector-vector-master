using Newtonsoft.Json;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public class NotificationInfo
    {
        [JsonIgnore]
        public virtual NotificationType Type { get; }
    }
}
