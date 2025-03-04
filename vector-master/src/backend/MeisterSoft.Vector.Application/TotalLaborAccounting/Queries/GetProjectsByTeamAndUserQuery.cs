using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting.Queries
{
    public sealed class GetProjectsByTeamAndUserQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetProjectsByTeamAndUserQuery(
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalLaborAccountingProjectModel[]> ExecuteAsync(Guid teamId, Guid userId,
            DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            if (await _existsQuery.ExecuteAsync<Team>(teamId) == false)
                throw new EntityNotFoundException<Team>(teamId);

            //todo: check user exists

            var projectsByUserAndTeam = await _getQueryableQuery.Execute<UserTeam>()
                .Where(userTeam => userTeam.TeamId == teamId)
                .Where(userTeam => userTeam.UserId == userId)
                .SelectMany(userTeam => userTeam.Team.StageMarkTeamRelations)
                .Select(smtr => new TotalLaborAccountingProjectModel
                {
                    ProjectId = smtr.StageMark.Stage.Project.Id,
                    ProjectName = smtr.StageMark.Stage.Project.Name
                })
                .Distinct()
                .ToArrayAsync();

            var data = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByDates(from, to)
                .ByOnlyStageMarks()
                .ByTeam(teamId)
                .ByUser(userId)
                .Select(utr => new
                {
                    utr.UserTask.Task.StageMark.Stage.ProjectId,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                })
                .GroupBy(a => a.ProjectId)
                .Select(groupByUser => new
                {
                    ProjectId = groupByUser.Key,
                    TotalPlannedMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.PlannedMinutes),
                    TotalAcceptedActualMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.NotAcceptedActualMinutes),
                })
                .ToArrayAsync();

            foreach (var projectByUserAndTeam in projectsByUserAndTeam)
            {
                var dataByProject = data.FirstOrDefault(dataItem => dataItem.ProjectId == projectByUserAndTeam.ProjectId);
                if (dataByProject != null)
                {
                    projectByUserAndTeam.TotalPlannedMinutes = dataByProject.TotalPlannedMinutes;
                    projectByUserAndTeam.TotalAcceptedActualMinutes = dataByProject.TotalAcceptedActualMinutes;
                    projectByUserAndTeam.TotalNotAcceptedActualMinutes = dataByProject.TotalNotAcceptedActualMinutes;
                }
            }

            return projectsByUserAndTeam;
        }
    }
}
