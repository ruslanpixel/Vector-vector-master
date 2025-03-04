using MeisterSoft.Common.Images.Client;
using MeisterSoft.Common.Images.Client.Exceptions;
using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public class GetImageFromProjectQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IProjectsRepository _projectsRepository;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IImagesClient _imagesClient;

        public GetImageFromProjectQuery(
            AccessToProjectChecker accessToProjectChecker,
            ICurrentUserStorage currentUserStorage,
            IProjectsRepository projectsRepository,
            IGetByIdQuery getByIdQuery,
            IImagesClient imagesClient)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _currentUserStorage = currentUserStorage;
            _projectsRepository = projectsRepository;
            _getByIdQuery = getByIdQuery;
            _imagesClient = imagesClient;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid projectId,
            ImageSizeQueryModel imageSizeQueryModel,
            ImageResizeOptionsQueryModel imageResizeOptionsQueryModel)
        {
            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId);

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            if (project.HasImage == false)
                throw new ImageNotSetException<Project>(projectId);

            ImageResizeOption resizeOption = default;
            if (imageResizeOptionsQueryModel.ResizeOption != null &&
                Enum.TryParse(imageResizeOptionsQueryModel.ResizeOption, out resizeOption) == false)
                throw new BadRequestException("Incorrect ResizeOption");

            string backgroundColor = imageResizeOptionsQueryModel.BackgroundColor;

            try
            {
                return await _imagesClient.Download(projectId, imageSizeQueryModel.Width, imageSizeQueryModel.Height,
                    resizeOption, backgroundColor);
            }
            catch (ImageNotFoundException)
            {
                Log.Warning("Project has image, but ImagesClient returned not found");
                throw new ImageNotSetException<Project>(projectId);
            }
        }
    }
}
