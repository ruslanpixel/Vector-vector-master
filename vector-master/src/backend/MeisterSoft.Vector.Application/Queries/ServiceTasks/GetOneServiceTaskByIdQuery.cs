using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.ServiceTasks;

namespace MeisterSoft.Vector.Application.Queries.ServiceTasks
{
    public class GetOneServiceTaskByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetOneServiceTaskByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<ServiceTaskGetModel> ExecuteAsync(Guid taskId)
        {
            StageTask task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId);

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            if (task.IsServiceTask() == false)
                throw new BadRequestException("Task is not a service task");

            return new ServiceTaskGetModel(task);
        }
    }
}
