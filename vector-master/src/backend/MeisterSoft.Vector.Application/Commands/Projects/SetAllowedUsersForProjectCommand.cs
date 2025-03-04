using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Projects;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Application.Commands.Projects;

namespace MeisterSoft.Vector.Application.Commands
{
    public class SetAllowedUsersForProjectCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ProjectAllowedUsersValidator _projectAllowedUsersValidator;
        private readonly ProjectsService _projectsService;
        private readonly IUpdateCommand _updateProjectCommand;

        public SetAllowedUsersForProjectCommand(
            IGetByIdQuery getByIdQuery,
            ProjectAllowedUsersValidator projectAllowedUsersValidator,
            ProjectsService projectsService,
            IUpdateCommand updateProjectCommand)
        {
            _getByIdQuery = getByIdQuery;
            _projectAllowedUsersValidator = projectAllowedUsersValidator;
            _projectsService = projectsService;
            _updateProjectCommand = updateProjectCommand;
        }

        public async Task ExecuteAsync(SetAllowedUsersForProjectModel setAllowedUsersForProjectModel)
        {
            var projectId = setAllowedUsersForProjectModel.ProjectId;
            var allowedUserIds = setAllowedUsersForProjectModel.AllowedUserIds;

            await _projectAllowedUsersValidator.ValidateAllowedUsers(allowedUserIds);

            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId, ignoreQueryFilters: false,
                $"{nameof(Project.AllowedUsers)}");

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            _projectsService.SetAllowedUsers(project, allowedUserIds);

            await _updateProjectCommand.ExecuteAsync(project);
        }
    }
}
