using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public enum NotificationType
    {
        YouHasNewTask,
        YouHasNewMark,
        YourEmployeePausedTask,
        YourEmployeeMovedTaskToReview,
        YouHasTaskToReview,
        TaskAssingedToYouChangedStatus,
        YouHasNewProject
    }
}
