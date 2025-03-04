using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{

    public sealed class GetTotalLaborAccountingProjectsQuery
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly ICurrentUserStorage _currentUserStorage;

        public GetTotalLaborAccountingProjectsQuery(
            IProjectsRepository projectsRepository,
            ITeamsRepository teamsRepository,
            IGetQueryableQuery getQueryableQuery,
            WithPeriodExpressions withPeriodExpressions,
            ICurrentUserStorage currentUserStorage)
        {
            _projectsRepository = projectsRepository;
            _teamsRepository = teamsRepository;
            _getQueryableQuery = getQueryableQuery;
            _withPeriodExpressions = withPeriodExpressions;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<TotalLaborAccountingProjectModel[]> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel,
            bool isOnlyByPeriod)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var query = _getQueryableQuery.Execute<UserTaskRelation>();

            if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
            {
                var allowedTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);
                query = query.ByTeams(allowedTeamIds);
            }

            var hoursByProjects = await query
                .ByDates(from, to)
                .ByOnlyStageMarks()
                .ByTeamNotNull()
                .Select(utr => new
                {
                    ProjectId = utr.UserTask.Task.StageMark.Stage.Project.Id,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                }).GroupBy(a => new
                {
                    a.ProjectId,
                })
                .Select(a => new
                {
                    a.Key.ProjectId,
                    TotalPlannedMinutes = a.Sum(x => x.PlannedMinutes),
                    TotalAcceptedActualMinutes = a.Sum(x => x.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = a.Sum(x => x.NotAcceptedActualMinutes),
                })
                .ToArrayAsync();

            var allowedProjects = await GetAllowedProjectsByPermissions(currentUser, isOnlyByPeriod, from, to);

            return allowedProjects.Select(p => new TotalLaborAccountingProjectModel
            {
                ProjectId = p.ProjectId,
                ProjectName = p.ProjectName,
                TotalPlannedMinutes = GetTotalPlannedMinutes(p.ProjectId),
                TotalAcceptedActualMinutes = GetTotalAcceptedActualMinutes(p.ProjectId),
                TotalNotAcceptedActualMinutes = GetTotalNotAcceptedActualMinutes(p.ProjectId)
            }).ToArray();

            int GetTotalPlannedMinutes(Guid projectId) => hoursByProjects
                .FirstOrDefault(p => p.ProjectId == projectId)?.TotalPlannedMinutes ?? 0;

            int GetTotalAcceptedActualMinutes(Guid projectId) => hoursByProjects
                .FirstOrDefault(p => p.ProjectId == projectId)?.TotalAcceptedActualMinutes ?? 0;

            int GetTotalNotAcceptedActualMinutes(Guid projectId) => hoursByProjects
                .FirstOrDefault(p => p.ProjectId == projectId)?.TotalNotAcceptedActualMinutes ?? 0;
        }

        private async Task<IEnumerable<AllowedProjectPair>> GetAllowedProjectsByPermissions(CurrentUserInfo currentUser,
            bool isOnlyByPeriod, DateTime from, DateTime to)
        {
            Expression<Func<Project, AllowedProjectPair>> projectSelector =
             p => new AllowedProjectPair { ProjectId = p.Id, ProjectName = p.Name };

            Expression<Func<Project, bool>> projectsCondition = null;
            if (isOnlyByPeriod)
                projectsCondition = _withPeriodExpressions.GetIntersectionExpression<Project>(from, to);

            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var myTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);

                    return await _projectsRepository.GetProjectsHavingAnyTeam(projectSelector, teamIds: myTeamIds,
                        projectsCondition);
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                {
                    return await _projectsRepository.GetProjectsByAllowedUser(projectSelector,
                        projectManagerId: currentUser.Id, projectsCondition);
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeamsAndProjects())
                {
                    var myTeamIds = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);

                    var projectsByTeams = await _projectsRepository.GetProjectsHavingAnyTeam(projectSelector, teamIds: myTeamIds,
                        projectsCondition);

                    var projectsByAllowedUsers = await _projectsRepository.GetProjectsByAllowedUser(projectSelector,
                        projectManagerId: currentUser.Id, projectsCondition);

                    return projectsByTeams.Union(projectsByAllowedUsers, new AllowedProjectPairEqualityComparer()).ToArray();
                }
            }

            return await _projectsRepository.GetAllProjects(projectSelector, projectsCondition);
        }

        [Obfuscation(Exclude = true)]
        private class AllowedProjectPair
        {
            public Guid ProjectId { get; set; }

            public string ProjectName { get; set; }
        }

        private class AllowedProjectPairEqualityComparer : IEqualityComparer<AllowedProjectPair>
        {
            public bool Equals(AllowedProjectPair x, AllowedProjectPair y)
            {
                return x.ProjectId == y.ProjectId;
            }

            public int GetHashCode(AllowedProjectPair obj)
            {
                return obj.ProjectId.GetHashCode();
            }
        }

    }
}
