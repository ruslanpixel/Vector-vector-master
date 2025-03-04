using MeisterSoft.Common.IntegrationTests;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class DocumentsClient : BaseClient
    {
        public DocumentsClient(HttpClientFacade client) : base(client, "documents")
        {

        }

        public async Task<Response> DeleteDocument(Guid documentId)
        {
            return await Delete($"{documentId}");
        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocument()
        {
            return await Get<DocumentInfoModel[]>($"");
        }

        public async Task<Response> GetDocumentById(Guid documentId)
        {
            return await Get($"{documentId}");
        }

        public async Task<Response<DocumentInfoModel>> CreateDocument(string fileName, string fileContent)
        {
            //todo: сделать свой контекст?
            MultipartFormDataContent content = new MultipartFormDataContent
            {
                { new StringContent(fileContent), "file", fileName }
            };

            var response = await _client.PostAsync("/api/documents/file", content);
            return await Response.CreateValueResponse<DocumentInfoModel>(response);
        }
    }
}
