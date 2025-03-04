using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class FoldersClientExtensions
    {
        public static async Task<Response<FolderModel>> CreateFolder(this FoldersClient foldersClient)
        {
            var folder = ModelFactory.Create<CreateFolderModel>();

            return await foldersClient.CreateFolder(folder);
        }

        public static async Task<Response<FolderModel>> CreateFolder(this FoldersClient foldersClient, Guid parentFolderId)
        {
            var folder = ModelFactory.Create<CreateFolderModel>();

            return await foldersClient.CreateFolder(folder, parentFolderId);
        }
    }
}
