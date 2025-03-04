using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.Iterations
{
    public class GetIterationsByTaskQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetIterationsByTaskQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<IterationListModel[]> ExecuteAsync(Guid taskId)
        {
            return (await _getQueryableQuery.Execute<Iteration>()
                .Where(i => i.TaskId == taskId)
                .OrderBy(i => i.CreatedDate)
                .Select(i => new
                {
                    Id = i.Id,
                    ActiveStatus = i.ActiveStatus,
                    CommentsCount = i.Comments.Count(),
                    StartDate = i.StartDate,
                    EndDate = i.EndDate
                }).ToArrayAsync())
                .Select(i => new IterationListModel
                {
                    DateRange = new IterationDateRangeModel(i.StartDate, i.EndDate),
                    Id = i.Id,
                    ActiveStatus = i.ActiveStatus,
                    CommentsCount = i.CommentsCount
                }).ToArray();
        }
    }
}
