using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting.Queries
{
    public sealed class GetByTeamChartQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly TotalLaborAccountingChartItemGrouper _totalLaborAccountingChartItemGrouper;

        public GetByTeamChartQuery(
            ITeamsRepository teamsRepository,
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery,
            TotalLaborAccountingChartItemGrouper totalLaborAccountingChartItemGrouper)
        {
            _teamsRepository = teamsRepository;
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
            _totalLaborAccountingChartItemGrouper = totalLaborAccountingChartItemGrouper;
        }

        public async Task<ActionResult<TotalLaborAccountingChartItemModel[]>> ExecuteAsync(
            Guid teamId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            IQueryable<UserTaskRelation> query = _getQueryableQuery.Execute<UserTaskRelation>();

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var containsInTeam = await _teamsRepository.ContainsUserInTeam(currentUser.Id, teamId);
                    if (containsInTeam == false)
                        throw new ForbiddenException("You cannot access to this team");
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                    query = query.ByAllowedUser(currentUser.Id);
            }

            var days = await query
                .ByOnlyStageMarks()
                .ByTeam(teamId)
                .ByDates(from, to)
                .ByTeamNotNull()
                .Select(utr => new
                {
                    utr.Date.Date,
                    utr.PlannedMinutes,
                    ActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0
                })
                .GroupBy(a => new { a.Date })
                .Select(g => new HoursWithDate
                {
                    Date = g.Key.Date,
                    TotalPlannedMinutes = g.Sum(gItem => gItem.PlannedMinutes),
                    TotalActualMinutes = g.Sum(gItem => gItem.ActualMinutes)
                })
                .OrderBy(a => a.Date)
                .ToArrayAsync();

            return _totalLaborAccountingChartItemGrouper.GroupDates(days, from, to);
        }
    }
}
