using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class ProjectsRepository : IProjectsRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public ProjectsRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid[]> GetAllowedUsersByProject(Guid projectId)
        {
            return await _getQueryableQuery.Execute<ProjectUser>()
                .Where(p => p.ProjectId == projectId)
                .Select(p => p.UserId)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<T>> GetAllProjects<T>(Expression<Func<Project, T>> projectSepector,
            Expression<Func<Project, bool>> projectCondition = null)
        {
            if (projectCondition == null)
                projectCondition = p => true;

            return await _getQueryableQuery.Execute<Project>()
                .AsNoTracking()
                .Where(projectCondition)
                .Select(projectSepector)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<T>> GetProjectsByAllowedUser<T>(Expression<Func<Project, T>> projectSepector,
            Guid allowedUserId, Expression<Func<Project, bool>> projectCondition = null)
        {
            if (projectCondition == null)
                projectCondition = p => true;

            return await _getQueryableQuery.Execute<Project>()
                .AsNoTracking()
                .Where(project => project.AllowedUsers.Any(allowedUser => allowedUser.UserId == allowedUserId))
                .Where(projectCondition)
                .Select(projectSepector)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<T>> GetProjectsHavingAnyTeam<T>(Expression<Func<Project, T>> projectSepector,
            IEnumerable<Guid> teamIds, Expression<Func<Project, bool>> projectCondition = null)
        {
            if (projectCondition == null)
                projectCondition = p => true;

            return await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .AsNoTracking()
                .Where(smtr => teamIds.Contains(smtr.TeamId))
                .Select(smtr => smtr.StageMark.Stage.Project)
                .Where(projectCondition)
                .Select(projectSepector)
                .Distinct()
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetProjectsContainedTeam(Guid teamId)
        {
            return await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.TeamId == teamId)
                .Select(smtr => smtr.StageMark.Stage.Project.Id)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<T>> GetTeamsByProject<T>(Guid projectId, 
            Expression<Func<StageMarkTeamRelation, T>> smtrSepector)
        {
            return await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                 .Where(smtr => smtr.StageMark.Stage.Project.Id == projectId)
                 .Select(smtrSepector)
                 .ToArrayAsync();
        }

        public async Task<string> GetProjectName(Guid projectId)
        {
            return await _getQueryableQuery.Execute<Project>()
                .Where(project => project.Id == projectId)
                .Select(project => project.Name)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UserContainsInAllowedUsers(Guid projectId, Guid userId)
        {
            return await _getQueryableQuery.Execute<ProjectUser>()
                .Where(projectUser => projectUser.ProjectId == projectId)
                .Where(projectUser => projectUser.UserId == userId)
                .AnyAsync();
        }
    }
}
