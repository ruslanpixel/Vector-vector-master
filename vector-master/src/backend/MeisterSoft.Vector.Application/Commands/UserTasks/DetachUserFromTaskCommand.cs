using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class DetachUserFromTaskCommand
    {
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DetachUserFromTaskCommand(
            IDomainEventPublisher domainEventPublisher,
            IGetUserByIdQuery getUserByIdQuery,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _domainEventPublisher = domainEventPublisher;
            _getUserByIdQuery = getUserByIdQuery;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(UserTaskModel userTaskModel)
        {
            Guid userId = userTaskModel.UserId.GetValueOrDefault();
            Guid taskId = userTaskModel.TaskId.GetValueOrDefault();

            await _getUserByIdQuery.ExecuteAsync(userId); // throw NotFoundException if userId not found in Auth

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}." +
                $"{nameof(UserTaskRelation.Comments)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            task.DetachUser(userId);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
