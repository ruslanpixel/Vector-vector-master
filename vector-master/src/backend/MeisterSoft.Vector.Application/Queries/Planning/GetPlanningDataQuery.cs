using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetPlanningDataQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetPlanningDataQuery(
            ITeamsRepository teamsRepository,
            WithPeriodExpressions withPeriodExpressions,
            IGetQueryableQuery getQueryableQuery)
        {
            _teamsRepository = teamsRepository;
            _withPeriodExpressions = withPeriodExpressions;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<PlanningDataModel> ExecuteAsync(DateTime from, DateTime to, Guid currentUserId,
            PlannedFiltersModel plannedFiltersModel)
        {
            var userIds = await _teamsRepository.GetMyUserIdsWithMe(currentUserId);

            var taskPeriodIntersectionExpression = _withPeriodExpressions
                .GetIntersectionExpressionByTaskFromUserTaskRelation(from, to);
            var userTaskRelationInfos = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByOnlyStageMarks()
                .Where(taskPeriodIntersectionExpression)
                .ByTasksCreatedByUsers(userIds)
                .Select(utr => new
                {
                    utr.UserTaskId,
                    utr.Date,
                    utr.PlannedMinutes,
                    utr.ActualMinutes,
                    utr.Status,
                    CommentsCount = utr.Comments.Count(comment => !comment.IsDeleted)
                })
                .ToArrayAsync();

            var items = userTaskRelationInfos
                .GroupBy(dataItem => dataItem.UserTaskId)
                .Select(groupByUserTaskId => new PlanningDataItemModel
                {
                    UserTaskId = groupByUserTaskId.Key.GetValueOrDefault(),
                    Dates = groupByUserTaskId
                        .Select(date => new PlanningDataItemDateModel
                        {
                            Date = date.Date,
                            PlannedMinutes = date.PlannedMinutes,
                            ActualMinutes = date.ActualMinutes,
                            Status = date.Status,
                            CommentsCount = date.CommentsCount
                        }).ToArray()
                }).ToArray();

            return new PlanningDataModel
            {
                Items = items
            };
        }
    }
}
