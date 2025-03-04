using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Commands.Iterations
{
    public class SetApprovingStatusToIterationCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUpdateCommand _updateCommand;

        public SetApprovingStatusToIterationCommand(
            IGetByIdQuery getByIdQuery,
            ICurrentUserStorage currentUserStorage,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _currentUserStorage = currentUserStorage;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid iterationId, IterationApprovingStatus approvingStatus)
        {
            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationId);

            if (iteration == null)
                throw new EntityNotFoundException<Iteration>(iterationId);

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(iteration.TaskId,
                $"{nameof(StageTask.Iterations)}.{nameof(Iteration.Comments)}",
                $"{nameof(StageTask.UserTasks)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(iterationId);

            var currentUser = (await _currentUserStorage.GetCurrentUserAsync())
                .ToDomainUser();

            task.SetApprovingStatus(iterationId, currentUser, approvingStatus);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
