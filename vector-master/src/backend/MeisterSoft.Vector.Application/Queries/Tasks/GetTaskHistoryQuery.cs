using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Tasks
{
    public sealed class GetTaskHistoryQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTaskHistoryQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TaskHistoryItemModel[]> ExecuteAsync(Guid markTaskId)
        {
            var items = await _getQueryableQuery.Execute<TaskHistoryItem>()
                .Where(item => item.TaskId == markTaskId)
                .OrderByDescending(item => item.Date)
                .ToArrayAsync();

            return items
                .Select(item => new TaskHistoryItemModel(item))
                .ToArray();
        }
    }
}
