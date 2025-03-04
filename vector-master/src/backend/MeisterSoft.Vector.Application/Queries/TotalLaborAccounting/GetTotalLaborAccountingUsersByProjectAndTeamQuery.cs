using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class GetTotalLaborAccountingUsersByProjectAndTeamQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ICurrentUserStorage _currentUserStorage;

        public GetTotalLaborAccountingUsersByProjectAndTeamQuery(
            IExistsQuery existsQuery,
            IProjectsRepository projectsRepository,
            ITeamsRepository teamsRepository,
            IGetQueryableQuery getQueryableQuery,
            ICurrentUserStorage currentUserStorage)
        {
            _existsQuery = existsQuery;
            _projectsRepository = projectsRepository;
            _teamsRepository = teamsRepository;
            _getQueryableQuery = getQueryableQuery;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<TotalLaborAccountingUserModel[]> ExecuteAsync(Guid projectId, Guid teamId,
            DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            if (await _existsQuery.ExecuteAsync<Team>(teamId) == false)
                throw new EntityNotFoundException<Team>(teamId);

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();
            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var userIdsByTeam = await _teamsRepository.GetUserIdsByTeamId(teamId);
                    if (userIdsByTeam.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to it team");
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                {
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);
                    if (allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeamsAndProjects())
                {
                    var userIdsByTeam = await _teamsRepository.GetUserIdsByTeamId(teamId);
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);
                    
                    if (userIdsByTeam.Contains(currentUser.Id) == false && allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }
            }

            return await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByOnlyStageMarks()
                .ByProject(projectId)
                .ByDatesWithDefaultDate(from, to)
                .ByTeam(teamId)
                .Select(utr => new
                {
                    utr.UserTask.UserId,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0
                }).GroupBy(a => new
                {
                    a.UserId
                })
                .Select(a => new TotalLaborAccountingUserModel
                {
                    UserId = a.Key.UserId,
                    TotalPlannedMinutes = a.Sum(x => x.PlannedMinutes),
                    TotalAcceptedActualMinutes = a.Sum(x => x.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = a.Sum(x => x.NotAcceptedActualMinutes)
                })
                .ToArrayAsync();
        }
    }
}
