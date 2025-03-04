using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class ChangeUserTaskStatusCommand
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public ChangeUserTaskStatusCommand(
            ICurrentUserStorage currentUserStorage,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _currentUserStorage = currentUserStorage;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(ChangeUserTaskStatusModel changeUserTaskStatusModel)
        {
            Guid taskId = changeUserTaskStatusModel.TaskId.Value;
            UserTaskStatus newStatus = changeUserTaskStatusModel.Status.Value;
            string message = changeUserTaskStatusModel.Message;

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}",
                $"{nameof(StageTask.StageMark)}.{nameof(StageMark.Mark)}",
                $"{nameof(StageTask.Iterations)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            task.ChangeUserTaskStatus(currentUserId, newStatus, message);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
