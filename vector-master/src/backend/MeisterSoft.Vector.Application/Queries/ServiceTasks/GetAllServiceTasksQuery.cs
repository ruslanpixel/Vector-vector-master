using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.ServiceTasks;

namespace MeisterSoft.Vector.Application.Queries.ServiceTasks
{
    public class GetAllServiceTasksQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllServiceTasksQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ServiceTaskGetModel[]> ExecuteAsync()
        {
            var tasks = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.StageId == null && task.StageMarkId == null) //todo: to expression
                .AsNoTracking()
                .ToArrayAsync();

            return tasks
                .Select(task => new ServiceTaskGetModel(task))
                .ToArray();
        }
    }
}
