using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Infrastructure.Queries;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetRootStageByProjectQuery : IGetRootStageByProjectQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetRootStageByProjectQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Stage> ExecuteAsync(Guid projectId)
        {
            //todo: убрать  .Include(s => s.Incomes) .Include(s => s.Expenses)
            return await _getQueryableQuery.Execute<Stage>()
                    .Include(s => s.Incomes)
                    .Include(s => s.Expenses)
                    .Where(s => s.ProjectId == projectId && s.Name == Stage.RootStageName)
                    .FirstOrDefaultAsync();
        }
    }
}
