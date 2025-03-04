using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetProjectByIdQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ProjectMapper _projectMapper;

        public GetProjectByIdQuery(
            AccessToProjectChecker accessToProjectChecker,
            ICurrentUserStorage currentUserStorage,
            IGetByIdQuery getByIdQuery,
            IGetQueryableQuery getQueryableQuery,
            ProjectMapper projectMapper)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _currentUserStorage = currentUserStorage;
            _getByIdQuery = getByIdQuery;
            _getQueryableQuery = getQueryableQuery;
            _projectMapper = projectMapper;
        }

        public async Task<ProjectGetModel> ExecuteAsync(Guid projectId)
        {
            Project project = await _getByIdQuery.ExecuteAsync<Project>(projectId,
                $"{nameof(Project.AllowedUsers)}",
                "Customer", "Subcontractors.Counterparty", "CustomerManagerContact", "CustomerContacts.Contact");

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            ShortProjectModel shortProject = await _projectMapper.MapToShort(project);

            DateRangeModel availableDateRange = await GetAvailableDateRange(projectId);

            return new ProjectGetModel(shortProject, project, availableDateRange);
        }

        private async Task<DateRangeModel> GetAvailableDateRange(Guid projectId)
        {
            var stagesByProjectWithoutRootQuery = _getQueryableQuery.Execute<Stage>()
                .Where(stage => stage.IsDeleted == false)
                .Where(stage => stage.ProjectId == projectId && stage.Name != Stage.RootStageName);

            if (stagesByProjectWithoutRootQuery.Any() == false)
                return null;

            DateTime availableStartDate = await stagesByProjectWithoutRootQuery
                .Select(stage => stage.StartDate)
                .MinAsync();

            DateTime availableEndDate = await stagesByProjectWithoutRootQuery
                .Select(stage => stage.EndDate)
                .MaxAsync();

            return new DateRangeModel(availableStartDate, availableEndDate);
        }
    }
}
