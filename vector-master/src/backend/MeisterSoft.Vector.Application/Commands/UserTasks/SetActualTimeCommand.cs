using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class SetActualTimeCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly UserTasksService _userTasksService;
        private readonly IUpdateCommand _updateCommand;

        public SetActualTimeCommand(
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

        public async Task ExecuteAsync(ActualTimePostModel actualTimeModel)
        {
            Guid taskId = actualTimeModel.TaskId.GetValueOrDefault();
            Guid? userTaskId = actualTimeModel.UserTaskId;
            Guid userId = actualTimeModel.UserId.GetValueOrDefault();
            DateTime date = actualTimeModel.Date.GetValueOrDefault();
            int minutes = actualTimeModel.Minutes.GetValueOrDefault();

            await _getUserByIdQuery.ExecuteAsync(userId); // check user exist

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId, "UserTasks.UserTaskRelations.Timesheet");
            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            await _userTasksService.SetActualTimeToTask(task, userId, date, minutes, userTaskId);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
