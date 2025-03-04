using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class SetMultipleActualTimeCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly UserTasksService _userTasksService;
        private readonly IUpdateCommand _updateCommand;

        public SetMultipleActualTimeCommand(
            IGetByIdQuery getByIdQuery,
            IGetUserByIdQuery getUserByIdQuery,
            UserTasksService userTasksService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _getUserByIdQuery = getUserByIdQuery;
            _userTasksService = userTasksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(MultipleTimeModel multipleTimeModel)
        {
            Guid taskId = multipleTimeModel.TaskId.Value;
            Guid userTaskId = multipleTimeModel.UserTaskId.GetValueOrDefault();
            Guid userId = multipleTimeModel.UserId.Value;
            int minutes = multipleTimeModel.Minutes.Value;
            DateTime[] days = multipleTimeModel.Days;

            await _getUserByIdQuery.ExecuteAsync(userId); // check user exist

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId, "UserTasks.UserTaskRelations.Timesheet");
            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            await _userTasksService.MultipleSetActualTimeToTask(task, userId, days, minutes, userTaskId);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
