using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting.Queries
{
    public sealed class GetTeamsQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTeamsQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalLaborAccountingTeamModel[]> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            var teamModels = await _getQueryableQuery.Execute<Team>()
                .Select(team => new TotalLaborAccountingTeamModel
                {
                    TeamId = team.Id,
                    TeamName = team.Name
                })
                .ToArrayAsync();

            var data = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByOnlyStageMarks()
                .ByDates(from, to)
                .Select(utr => new
                {
                    utr.UserTask.TeamId,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0
                })
                .GroupBy(a => a.TeamId)
                .Select(groupByTeam => new
                {
                    TeamId = groupByTeam.Key,
                    TotalPlannedMinutes = groupByTeam.Sum(groupByTeamItem => groupByTeamItem.PlannedMinutes),
                    TotalAcceptedActualMinutes = groupByTeam.Sum(groupByTeamItem => groupByTeamItem.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = groupByTeam.Sum(groupByTeamItem => groupByTeamItem.NotAcceptedActualMinutes)
                })
                .ToArrayAsync();

            foreach (var teamModel in teamModels)
            {
                var dataByTeam = data.FirstOrDefault(d => d.TeamId == teamModel.TeamId);

                if (dataByTeam != null)
                {
                    teamModel.TotalPlannedMinutes = dataByTeam.TotalPlannedMinutes;
                    teamModel.TotalAcceptedActualMinutes = dataByTeam.TotalAcceptedActualMinutes;
                    teamModel.TotalNotAcceptedActualMinutes = dataByTeam.TotalNotAcceptedActualMinutes;
                }
            }

            return teamModels;
        }
    }
}
