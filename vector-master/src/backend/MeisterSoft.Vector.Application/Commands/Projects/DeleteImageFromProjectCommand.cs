using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Projects;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public class DeleteImageFromProjectCommand
    {
        private readonly IImagesClient _imagesClient;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ProjectsService _projectsService;
        private readonly IUpdateCommand _updateCommand;

        public DeleteImageFromProjectCommand(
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

        public async Task ExecuteAsync(Guid projectId)
        {
            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId);

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            //todo: добавить метод в сервис и клиент и раскомментировать
            //await _imagesClient.Delete(projectId);

            _projectsService.UnsetHasImage(project);

            await _updateCommand.ExecuteAsync(project);
        }
    }
}
