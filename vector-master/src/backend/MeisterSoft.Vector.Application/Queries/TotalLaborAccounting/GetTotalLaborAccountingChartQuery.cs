using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class GetTotalLaborAccountingChartQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly IProjectsRepository _projectsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly TotalLaborAccountingChartItemGrouper _totalLaborAccountingChartItemGrouper;

        public GetTotalLaborAccountingChartQuery(
            ITeamsRepository teamsRepository,
            IProjectsRepository projectsRepository,
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery,
            WithPeriodExpressions withPeriodExpressions,
            TotalLaborAccountingChartItemGrouper totalLaborAccountingChartItemGrouper)
        {
            _teamsRepository = teamsRepository;
            _projectsRepository = projectsRepository;
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
            _withPeriodExpressions = withPeriodExpressions;
            _totalLaborAccountingChartItemGrouper = totalLaborAccountingChartItemGrouper;
        }

        public async Task<TotalLaborAccountingChartItemModel[]> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel, bool isOnlyByPeriod)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            var query = _getQueryableQuery.Execute<UserTaskRelation>();

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var allowedTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);
                    query = query.ByTeams(allowedTeamIds);
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                    query = query.ByAllowedUser(currentUser.Id);
            }

            if (isOnlyByPeriod)
            {
                var expression =
                    _withPeriodExpressions.GetIntersectionExpressionByProjectFromUserTaskRelation(from, to);
                query = query.Where(expression);
            }

            var days = await query
                .ByOnlyStageMarks()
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
