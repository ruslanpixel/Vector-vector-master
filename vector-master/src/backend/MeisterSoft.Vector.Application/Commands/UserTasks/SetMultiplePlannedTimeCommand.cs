using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class SetMultiplePlannedTimeCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly UserTasksService _userTasksService;

        public SetMultiplePlannedTimeCommand(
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

        public async Task ExecuteAsync(MultipleTimeModel multipleTimeModel)
        {
            Guid userId = multipleTimeModel.UserId.GetValueOrDefault();
            Guid userTaskId = multipleTimeModel.UserTaskId.GetValueOrDefault();
            Guid taskId = multipleTimeModel.TaskId.GetValueOrDefault();
            int hours = multipleTimeModel.Minutes.GetValueOrDefault();
            DateTime[] days = multipleTimeModel.Days;

            await _getUserByIdQuery.ExecuteAsync(userId); // check user exist

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId, "UserTasks.UserTaskRelations.Timesheet");
            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            await _userTasksService.MultipleSetPlannedTimeToTask(task, userId, days, hours);

            await _updateCommand.ExecuteAsync(task);

            _domainEventPublisher.Publish(new PlannedTimeSetEvent());
        }
    }
}
