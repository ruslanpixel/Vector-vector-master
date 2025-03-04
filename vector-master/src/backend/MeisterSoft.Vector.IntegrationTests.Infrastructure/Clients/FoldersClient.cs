using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class FoldersClient : BaseClient
    {
        public FoldersClient(HttpClientFacade client) : base(client, "folders")
        {

        }

        public async Task<Response<FolderModel>> GetFolderById(Guid folderId)
        {
            return await Get<FolderModel>($"{folderId}");
        }

        public async Task<Response> UpdateFolder(Guid folderId, UpdateFolderModel updateFolderModel)
        {
            return await Put($"{folderId}", updateFolderModel);
        }

        public async Task<Response<FolderModel>> CreateFolder(CreateFolderModel createFolderModel, Guid? parentId = null)
        {
            string relativeUrl = "";

            if (parentId.HasValue)
                relativeUrl += $"?parentId={parentId}";

            return await Post<FolderModel>(relativeUrl, createFolderModel);
        }

        public async Task<Response> DeleteFolder(Guid folderId)
        {
            return await Delete($"{folderId}");
        }

        public async Task<Response<FolderNodeModel[]>> GetTree()
        {
            return await Get<FolderNodeModel[]>($"tree");
        }
    }
}
