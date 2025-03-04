using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.StageMarks;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;

namespace MeisterSoft.Vector.Domain.EventHandlers.StageMarks
{
    public class StageMarkCreatedEventHandler : IDomainEventHandler<StageMarkCreatedEvent>
    {
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly INotificationsCenter _notificationsCenter;

        public StageMarkCreatedEventHandler(
            IStageMarksRepository stageMarksRepository,
            INotificationsCenter notificationsCenter)
        {
            _stageMarksRepository = stageMarksRepository;
            _notificationsCenter = notificationsCenter;
        }

        public async Task Handle(StageMarkCreatedEvent domainEvent)
        {
            var info = new YouHasNewMarkNotificationInfo(
                whoCreatedMarkUserId: domainEvent.WhoCreatedMarkUserId,
                stageMarkId: domainEvent.StageMarkId);

            IEnumerable<Guid> targetUserIds =
                 await _stageMarksRepository.GetTeamleadersByStageMark(domainEvent.StageMarkId);

            await _notificationsCenter.CreateNotification(info, targetUserIds, domainEvent.Date);
        }
    }
}
