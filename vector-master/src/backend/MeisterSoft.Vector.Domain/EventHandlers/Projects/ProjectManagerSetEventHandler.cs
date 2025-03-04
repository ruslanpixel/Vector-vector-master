using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Projects
{
    public sealed class ProjectManagerSetEventHandler : IDomainEventHandler<ProjectManagerSetEvent>
    {
        private readonly INotificationsCenter _notificationsCenter;

        public ProjectManagerSetEventHandler(INotificationsCenter notificationsCenter)
        {
            _notificationsCenter = notificationsCenter;
        }

        public async Task Handle(ProjectManagerSetEvent domainEvent)
        {
            var info = new YouHasNewProjectNotificationInfo(
                projectId: domainEvent.ProjectId,
                whoAssignedUserId: domainEvent.UserId);

            var targetUserIds = new[] { domainEvent.ProjectManagerId };

            await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
        }
    }
}
