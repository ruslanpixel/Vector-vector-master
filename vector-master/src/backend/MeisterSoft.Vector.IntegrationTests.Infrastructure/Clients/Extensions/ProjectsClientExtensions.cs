using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Projects;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class ProjectsClientExtensions
    {
        public static async Task<Response<ProjectGetModel>> CreateProject(this ProjectsClient projectsClient, System.Guid counterpartyId)
        {
            var project = ModelFactory.Create<ProjectPostModel>();
            project.Customer = new CounterpartyModel { Id = counterpartyId };

            return await projectsClient.CreateProject(project);
        }

        public static async Task<Response> SetImage(this ProjectsClient projectsClient,
            ProjectGetModel project, TestFileData testFileData)
        {
            return await projectsClient.SetImage(project.Id, testFileData);
        }

        public static async Task<FileResponse> GetImage(this ProjectsClient projectsClient,
           ProjectGetModel project)
        {
            return await GetImage(projectsClient, project.Id);
        }

        public static async Task<FileResponse> GetImage(this ProjectsClient counterpartiesClient,
            Guid counterpartyId)
        {
            ImageSizeQueryModel imageSizeQueryModel = new ImageSizeQueryModel
            {
                Width = null,
                Height = null
            };

            ImageResizeOptionsQueryModel imageResizeOptionsQueryModel = new ImageResizeOptionsQueryModel
            {
                ResizeOption = null,
                BackgroundColor = null
            };

            return await counterpartiesClient.GetImage(counterpartyId,
                imageSizeQueryModel, imageResizeOptionsQueryModel);
        }

        //todo: rename to SetAllowedUsers
        public static async Task<Response> SetManager(this ProjectsClient projectsClient, Guid projectId, Guid managerId)
        {
            return await projectsClient.SetAllowedUsers(new SetAllowedUsersForProjectModel
            {
                ProjectId = projectId,
                AllowedUserIds = new[] { managerId }
            });
        }

        public static async Task<Response> DeleteImage(this ProjectsClient projectsClient,
            ProjectGetModel project)
        {
            return await projectsClient.DeleteImage(project.Id);
        }
    }
}
