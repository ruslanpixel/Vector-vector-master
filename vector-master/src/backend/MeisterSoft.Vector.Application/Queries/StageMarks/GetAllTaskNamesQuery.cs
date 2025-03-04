using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.StageMarks
{
    public sealed class GetAllTaskNamesQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllTaskNamesQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<string[]> ExecuteAsync(Guid stageMarkId)
        {
            return await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.StageMarkId == stageMarkId)
                .Select(task => task.Name)
                .ToArrayAsync();
        }
    }
}
