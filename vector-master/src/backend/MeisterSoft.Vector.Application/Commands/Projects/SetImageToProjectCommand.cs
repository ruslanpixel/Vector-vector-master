using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Domain.Projects;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public class SetImageToProjectCommand
    {
        private readonly IImagesClient _imagesClient;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ProjectsService _projectsService;
        private readonly IUpdateCommand _updateCommand;

        public SetImageToProjectCommand(
            IImagesClient imagesClient,
            IGetByIdQuery getByIdQuery,
            ProjectsService projectsService,
            IUpdateCommand updateCommand)
        {
            _imagesClient = imagesClient;
            _getByIdQuery = getByIdQuery;
            _projectsService = projectsService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid projectId, IFormFile file)
        {
            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId);

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            await _imagesClient.Upload(projectId, file.FileName, file.OpenReadStream(), file.ContentType);

            _projectsService.SetHasImage(project);

            await _updateCommand.ExecuteAsync(project);
        }
    }
}
