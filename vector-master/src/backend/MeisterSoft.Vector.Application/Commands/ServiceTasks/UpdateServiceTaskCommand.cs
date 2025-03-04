using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.Domain.Events.ServiceTasks;
using MeisterSoft.Vector.Domain.Infrastructure;

namespace MeisterSoft.Vector.Application.Commands.ServiceTasks
{
    public class UpdateServiceTaskCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public UpdateServiceTaskCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand,
            IDomainEventPublisher domainEventPublisher)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task ExecuteAsync(Guid taskId, ServiceTaskPutModel serviceTaskModel)
        {
            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId);

            if (task == null || task.IsServiceTask() == false)
                throw new EntityNotFoundException<StageTask>(taskId);

            task.Name = serviceTaskModel.Name;
            task.Description = serviceTaskModel.Description;
            task.ShortName = serviceTaskModel.ShortName;

            _domainEventPublisher.Publish(new ServiceTaskUpdatedEvent());

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
