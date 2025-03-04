using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    public sealed class NewTaskToReviewEventHandler : IDomainEventHandler<NewTaskToReviewEvent>
    {
        private readonly INotificationsCenter _notificationsCenter;
        private readonly IMarkTasksRepository _tasksRepository;

        public NewTaskToReviewEventHandler(
            INotificationsCenter notificationsCenter,
            IMarkTasksRepository tasksRepository)
        {
            _notificationsCenter = notificationsCenter;
            _tasksRepository = tasksRepository;
        }

        public async Task Handle(NewTaskToReviewEvent domainEvent)
        {
            var info = new YouHasTaskToReviewNotificationInfo(
                taskId: domainEvent.TaskId,
                iterationId: domainEvent.IterationId,
                checkingRole: domainEvent.CheckingRole);

            List<Guid> targetUserIds = new List<Guid>();

            switch (domainEvent.CheckingRole)
            {
                case CheckListRole.Teamleader:
                    {
                        var teamleaderIds = await _tasksRepository.GetTeamleadersByMarkTask(domainEvent.TaskId);
                        targetUserIds.AddRange(teamleaderIds);

                        break;
                    }
                case CheckListRole.ProjectManager:
                    {
                        var allowedUserIds = await _tasksRepository.GetAllowedUsersForProjectByMarkTask(domainEvent.TaskId);
                        targetUserIds.AddRange(allowedUserIds);

                        break;
                    }
                default:
                    throw new Exception($"Unsupported {nameof(CheckListRole)} value");
            }

            await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
        }
    }
}
