using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetPlanningQuery
    {
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly GetPlanningLegendQuery _getPlanningLegendQuery;
        private readonly GetPlanningDataQuery _getPlanningDataQuery;

        public GetPlanningQuery(
            WithPeriodExpressions withPeriodExpressions,
            IGetQueryableQuery getQueryableQuery,
            ICurrentUserStorage currentUserStorage,
            GetPlanningLegendQuery getPlanningLegendQuery,
            GetPlanningDataQuery getPlanningDataQuery)
        {
            _withPeriodExpressions = withPeriodExpressions;
            _getQueryableQuery = getQueryableQuery;
            _currentUserStorage = currentUserStorage;
            _getPlanningLegendQuery = getPlanningLegendQuery;
            _getPlanningDataQuery = getPlanningDataQuery;
        }

        public async Task<PlanningModel> ExecuteAsync(PlannedFiltersModel plannedFiltersModel)
        {
            DateTime from = plannedFiltersModel.Duration.Start.Value;
            DateTime to = plannedFiltersModel.Duration.End.Value;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            (PlanningLegendModel legend, Guid[] performerIds) = await _getPlanningLegendQuery
                .ExecuteAsync(from, to, currentUserId, plannedFiltersModel);
            var data = await _getPlanningDataQuery.ExecuteAsync(from, to, currentUserId, plannedFiltersModel);
            var validFilterValues = await GetValidFilterValues(from, to, currentUserId, performerIds);

            return new PlanningModel
            {
                Legend = legend,
                Data = data,
                ValidFilterValues = validFilterValues
            };
        }

        private async Task<PlanningValidFilterValuesModel> GetValidFilterValues(DateTime from, DateTime to,
            Guid currentUserId, Guid[] performerIds)
        {         
            var query = await _getQueryableQuery.Execute<UserTeam>()
                     .Where(userTeam => userTeam.UserId == currentUserId)
                     .SelectMany(userTeam => userTeam.Team.StageMarkTeamRelations)
                     .Where(smtr => !smtr.IsDeleted)
                     .Select(smtr => smtr.StageMark)
                     .OrderByDescending(sm => sm.CreatedDate)
                     .Distinct()
                     .Select(sm => new
                     {
                         MarkId = sm.MarkId,
                         MarkName = sm.Mark.Title //todo: partMarkName
                                ?? sm.Mark.ParentMark.Title + " " + (sm.Mark.Index + 1),
                         StageId = sm.Stage.Id,
                         StageName = sm.Stage.Name,
                         ProjectId = sm.Stage.Project.Id,
                         ProjectName = sm.Stage.Project.Name,
                         ProjectShortName = sm.Stage.Project.ShortName,
                         ProjectCode = sm.Stage.Project.Code,
                     }).ToArrayAsync();

            var projects = query
                .GroupBy(a => new
                {
                    Id = a.ProjectId,
                    Name = a.ProjectName,
                    a.ProjectShortName,
                    a.ProjectCode
                })
                .Select(groupByProject => new PlanningValidFilterValuesProjectModel
                {
                    Id = groupByProject.Key.Id,
                    Name = groupByProject.Key.Name,
                    ShortName = groupByProject.Key.ProjectShortName,
                    Code = groupByProject.Key.ProjectCode,
                    Stages = query
                        .Where(a=>a.ProjectId == groupByProject.Key.Id)
                        .GroupBy(a => new
                        {
                            Id = a.StageId,
                            Value = a.StageName,
                        })
                        .Select(groupByStage => new IdValueModel
                        {
                            Id = groupByStage.Key.Id,
                            Value = groupByStage.Key.Value,
                        })
                        .ToArray()
                })
                .ToArray();
                      
            Guid[] markIds = query
                .Select(a => a.MarkId)
                .Distinct()
                .ToArray();

            return new PlanningValidFilterValuesModel
            {
                Projects = projects,
                MarkIds = markIds,
                UserIds = performerIds
            };
        }
    }
}
