using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public sealed class GetAllProjectsListQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllProjectsListQuery(
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery)
        {
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ProjectListModel[]> ExecuteAsync()
        {
            IQueryable<Project> projectsQuery = _getQueryableQuery.Execute<Project>()
                .AsNoTracking()
                .OrderByDescending(project => project.CreatedDate);

            projectsQuery = await CheckPermissionsAndApplyQueryFilter(projectsQuery);

            var allProjects = await projectsQuery
                .ToArrayAsync();

            return allProjects
                .Select(project => new ProjectListModel(project))
                .ToArray();
        }

        //todo: универсиализировать с AccessToProjectChecker
        private async Task<IQueryable<Project>> CheckPermissionsAndApplyQueryFilter(IQueryable<Project> projectsQuery)
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.HasPermission(Api.Permissions.Projects.Read) == false)
            {
                if (currentUser.HasPermission(Api.Permissions.Projects.ReadOnlyMine))
                {
                    projectsQuery = projectsQuery.Where(project => project.AllowedUsers
                        .Any(allowedUser => allowedUser.UserId == currentUser.Id));
                }
                else
                    throw new ForbiddenException("You cannot read projects");
            }

            return projectsQuery;
        }
    }
}
