using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class GetTotalLaborAccountingByProjectChartQuery
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITeamsRepository _teamsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly TotalLaborAccountingChartItemGrouper _totalLaborAccountingChartItemGrouper;

        public GetTotalLaborAccountingByProjectChartQuery(
            IProjectsRepository projectsRepository,
            ITeamsRepository teamsRepository,
            ICurrentUserStorage currentUserStorage,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery,
            TotalLaborAccountingChartItemGrouper totalLaborAccountingChartItemGrouper)
        {
            _projectsRepository = projectsRepository;
            _teamsRepository = teamsRepository;
            _currentUserStorage = currentUserStorage;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
            _totalLaborAccountingChartItemGrouper = totalLaborAccountingChartItemGrouper;
        }

        public async Task<ActionResult<TotalLaborAccountingChartItemModel[]>> ExecuteAsync(
            Guid projectId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            IQueryable<UserTaskRelation> query = _getQueryableQuery.Execute<UserTaskRelation>();
          
            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var allowedTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);
                    query = query.ByTeams(allowedTeamIds);
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                {
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);
                    if (allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }
            }

            var days = await query
                .ByOnlyStageMarks()
                .ByProject(projectId)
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
