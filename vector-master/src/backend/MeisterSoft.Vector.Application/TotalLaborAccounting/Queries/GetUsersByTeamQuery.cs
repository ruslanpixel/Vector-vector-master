using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting.Queries
{
    public sealed class GetUsersByTeamQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetUsersByTeamQuery(
            IExistsQuery existsQuery,
            ITeamsRepository teamsRepository,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _teamsRepository = teamsRepository;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalLaborAccountingUserModel[]> ExecuteAsync(Guid teamId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            if (await _existsQuery.ExecuteAsync<Team>(teamId) == false)
                throw new EntityNotFoundException<Team>(teamId);

            var userIds = await _teamsRepository.GetUserIds(teamId);

            var data = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByDates(from, to)
                .ByOnlyStageMarks()
                .ByTeam(teamId)
                .Select(utr => new
                {
                    utr.UserTask.UserId,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0
                })
                .GroupBy(a => a.UserId)
                .Select(groupByUser => new TotalLaborAccountingUserModel
                {
                    UserId = groupByUser.Key,
                    TotalPlannedMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.PlannedMinutes),
                    TotalAcceptedActualMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = groupByUser.Sum(groupByTeamItem => groupByTeamItem.NotAcceptedActualMinutes)
                })
                .ToArrayAsync();

            var result = new List<TotalLaborAccountingUserModel>();

            foreach (var userId in userIds)
            {   
                var userModel = new TotalLaborAccountingUserModel
                {
                    UserId = userId
                };

                var dataByUser = data.FirstOrDefault(dataItem => dataItem.UserId == userId);

                if (dataByUser != null)
                {
                    userModel.TotalPlannedMinutes = dataByUser.TotalPlannedMinutes;
                    userModel.TotalAcceptedActualMinutes = dataByUser.TotalAcceptedActualMinutes;
                    userModel.TotalNotAcceptedActualMinutes = dataByUser.TotalNotAcceptedActualMinutes;
                }

                result.Add(userModel);
            }

            return result.ToArray();
        }
    }
}
