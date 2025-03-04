using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class SetPlannedTimeCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly UserTasksService _userTasksService;

        public SetPlannedTimeCommand(
            IGetByIdQuery getByIdQuery,
            IGetUserByIdQuery getUserByIdQuery,
            IUpdateCommand updateCommand,
            IDomainEventPublisher domainEventPublisher,
            UserTasksService userTasksService)
        {
            _getByIdQuery = getByIdQuery;
            _getUserByIdQuery = getUserByIdQuery;
            _updateCommand = updateCommand;
            _domainEventPublisher = domainEventPublisher;
            _userTasksService = userTasksService;
        }

        public async Task ExecuteAsync(PlannedTimeModel plannedTime)
        {
            Guid userId = plannedTime.UserId.GetValueOrDefault();
            Guid taskId = plannedTime.TaskId.GetValueOrDefault();
            DateTime date = plannedTime.Date.GetValueOrDefault();
            int minutes = plannedTime.Minutes.GetValueOrDefault();

            await _getUserByIdQuery.ExecuteAsync(userId); // check user exist

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId, "UserTasks.UserTaskRelations.Timesheet");
            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            await _userTasksService.SetPlannedTimeToTask(task, userId, date, minutes);

            await _updateCommand.ExecuteAsync(task);

            _domainEventPublisher.Publish(new PlannedTimeSetEvent());
        }
    }
}
