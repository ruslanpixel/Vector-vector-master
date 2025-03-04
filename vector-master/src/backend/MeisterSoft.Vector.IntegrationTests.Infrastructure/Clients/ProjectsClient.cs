using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Application.Models.Stages;
using Newtonsoft.Json.Linq;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class ProjectsClient : BaseClient
    {
        public ProjectsClient(HttpClientFacade client) : base(client, "projects")
        {

        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocuments(Guid projectId)
        {
            return await Get<DocumentInfoModel[]>($"{projectId}/documents");
        }

        public async Task<Response<ProjectGetModel>> GetProjectsById(Guid projectId)
        {
            return await Get<ProjectGetModel>($"{projectId}");
        }

        public async Task<Response> AttachDocuments(Guid projectId, IEnumerable<Guid> documentIds)
        {
            return await Post($"{projectId}/attach-documents", documentIds);
        }

        public async Task<Response> UpdateProject(Guid projectId, ProjectPutModel updateProjectModel)
        {
            return await Put($"{projectId}", updateProjectModel);
        }

        public async Task<Response> SetAllowedUsers(SetAllowedUsersForProjectModel setAllowedUsersForProjectModel)
        {
            return await Post($"allowed-users", setAllowedUsersForProjectModel);
        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocumentsWithInclude(Guid projectId)
        {
            return await Get<DocumentInfoModel[]>($"{projectId}/all-documents");
        }

        public async Task<Response<ProjectGetModel>> CreateProject(ProjectPostModel createProjectModel)
        {
            return await Post<ProjectGetModel>($"", createProjectModel);
        }

        public async Task<Response<ProjectListModel[]>> GetAllList()
        {
            return await Get<ProjectListModel[]>($"list");
        }

        public async Task<Response<StageExtendNoteModel[]>> GetStagesTree(Guid projectId)
        {
            return await Get<StageExtendNoteModel[]>($"{projectId}/stages-tree");
        }

        public async Task<Response<JToken>> GetStageIndexesTree(Guid projectId)
        {
            return await Get<JToken>($"{projectId}/stage-indexes-tree");
        }

        public async Task<Response> ChangeTreeParents(ChangeStagesTreeParentsModel changeStagesTreeParentsModel)
        {
            return await Post($"change-tree-parents", changeStagesTreeParentsModel);
        }

        public async Task<Response> SetImage(Guid projectId, TestFileData testFileData)
        {
            var response = await _client.PutAsync($"api/projects/{projectId}/image",
                testFileData.ToFileContent());

            return await Response.CreateResponse(response);
        }

        public async Task<FileResponse> GetImage(Guid projectId, ImageSizeQueryModel imageSizeQueryModel,
          ImageResizeOptionsQueryModel imageResizeOptionsQueryModel)
        {
            var relativeUrl = $"api/projects/{projectId}/image" +
                $"?Width={imageSizeQueryModel.Width?.ToString()}" +
                $"&Height={imageSizeQueryModel.Height?.ToString()}" +
                $"&BackgroundColor={imageResizeOptionsQueryModel.BackgroundColor}";

            if (imageResizeOptionsQueryModel.ResizeOption != null)
                relativeUrl += $"&ResizeOption={imageResizeOptionsQueryModel.ResizeOption}";

            var response = await _client.GetAsync(relativeUrl);

            return await Response.CreateFileResponse(response);
        }

        public async Task<Response> DeleteImage(Guid projectId)
        {
            return await Delete($"{projectId}/image");
        }
    }
}
