using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    public sealed class GetTotalLaborAccountingTeamsByProjectQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly IProjectsRepository _projectsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ICurrentUserStorage _currentUserStorage;

        public GetTotalLaborAccountingTeamsByProjectQuery(
            ITeamsRepository teamsRepository,
            IProjectsRepository projectsRepository,
            IGetQueryableQuery getQueryableQuery,
            ICurrentUserStorage currentUserStorage)
        {
            _teamsRepository = teamsRepository;
            _projectsRepository = projectsRepository;
            _getQueryableQuery = getQueryableQuery;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<TotalLaborAccountingTeamModel[]> ExecuteAsync(
            Guid projectId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            IEnumerable<Guid> allowedTeamIds = null;

            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    allowedTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                {
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);
                    if (allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }
            }

            var results = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByProject(projectId)
                .ByDatesWithDefaultDate(from, to)
                .ByOnlyStageMarks()
                .Select(utr => new
                {
                    utr.UserTask.TeamId,
                    TeamName = utr.UserTask.Team.Name,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                }).GroupBy(a => new
                {
                    a.TeamId,
                    a.TeamName
                })
                .Select(a => new TotalLaborAccountingTeamModel
                {
                    TeamId = a.Key.TeamId, //todo: делать GetValueOrDefault?
                    TeamName = a.Key.TeamName,
                    TotalPlannedMinutes = a.Sum(x => x.PlannedMinutes),
                    TotalAcceptedActualMinutes = a.Sum(x => x.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = a.Sum(x => x.NotAcceptedActualMinutes)
                })
                .ToListAsync();

            var teamsByProject = await _projectsRepository.GetTeamsByProject(projectId, smtr => new TotalLaborAccountingTeamModel
            {
                TeamId = smtr.Team.Id,
                TeamName = smtr.Team.Name,
                TotalPlannedMinutes = 0,
                TotalAcceptedActualMinutes = 0,
                TotalNotAcceptedActualMinutes = 0
            });

            // Добавляем удалённые команды по которым небыло UserTasks
            foreach (var teamByProject in teamsByProject)
            {
                if (results.Any(x => x.TeamId == teamByProject.TeamId) == false)
                    results.Add(teamByProject);
            }

            if (allowedTeamIds != null)
            {
                results = results
                    .Where(r => allowedTeamIds.Contains(r.TeamId.GetValueOrDefault()))
                    .ToList();

                if (results.Count() == 0)
                    throw new ForbiddenException("You cannot access to this project");
            }

            return results.ToArray();
        }

        [Obfuscation(Exclude = true)]
        private class TeamPair
        {
            public Guid TeamId { get; set; }

            public string TeamName { get; set; }
        }
    }
}
