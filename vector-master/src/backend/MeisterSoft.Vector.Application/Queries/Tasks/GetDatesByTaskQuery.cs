using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Tasks
{
    public sealed class GetDatesByTaskQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetDatesByTaskQuery(
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TaskDatesModel> ExecuteAsync(Guid markTaskId, Guid? userTaskId)
        {
            if (await _existsQuery.ExecuteAsync<StageTask>(markTaskId) == false)
                throw new EntityNotFoundException<StageTask>(markTaskId);

            if (userTaskId == null)
                userTaskId = await _getQueryableQuery.Execute<UserTask>()
                    .Where(userTask => userTask.TaskId == markTaskId)
                    .Where(userTask => userTask.IsDetached == false)
                    .Select(userTask => userTask.Id)
                    .FirstOrDefaultAsync();

            var dates = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByTask(markTaskId)
                .WithoutDefaultDate()
                .ByUserTask(userTaskId.Value)
                .Select(utr => new TaskDateModel
                {
                    Date = utr.Date,
                    PlannedMinutes = utr.PlannedMinutes,
                    ActualMinutes = utr.ActualMinutes,
                    Status = utr.Status,
                    CommentsCount = utr.Comments.Where(comment => !comment.IsDeleted).Count()
                })
                .ToArrayAsync();

            return new TaskDatesModel
            {
                Dates = dates
            };
        }
    }
}
