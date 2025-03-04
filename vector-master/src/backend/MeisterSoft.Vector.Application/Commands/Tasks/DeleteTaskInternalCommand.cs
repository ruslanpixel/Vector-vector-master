using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Tasks
{
    public class DeleteTaskInternalCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteTaskInternalCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid taskId)
        {
            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}",
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            task.Delete();

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
