using System;

namespace MeisterSoft.Vector.Domain.Entities.Notifications
{
    public class YouHasNewProjectNotificationInfo : NotificationInfo
    {
        public override NotificationType Type => NotificationType.YouHasNewProject;

        public Guid WhoAssignedUserId { get; }

        public Guid ProjectId { get; }

        private YouHasNewProjectNotificationInfo()
        {

        }

        public YouHasNewProjectNotificationInfo(Guid projectId, Guid whoAssignedUserId)
        {
            ProjectId = projectId;
            WhoAssignedUserId = whoAssignedUserId;
        }
    }
}
