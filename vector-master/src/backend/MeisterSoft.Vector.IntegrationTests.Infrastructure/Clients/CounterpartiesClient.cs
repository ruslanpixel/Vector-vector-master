using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class CounterpartiesClient : BaseClient
    {
        public CounterpartiesClient(HttpClientFacade client) : base(client, "counterparties")
        {

        }

        public async Task<Response<CounterpartyModel[]>> GetAllCounterparties()
        {
            return await Get<CounterpartyModel[]>($"");
        }

        public async Task<Response<CounterpartyModel>> CreateCounterparty(
            CreateCounterpartyModel createCounterpartyModel)
        {
            return await Post<CounterpartyModel>($"", createCounterpartyModel);
        }

        public async Task<Response> SetImage(Guid counterpartyId, TestFileData testFileData)
        {
            var response = await _client.PutAsync($"api/counterparties/{counterpartyId}/image",
                testFileData.ToFileContent());

            return await Response.CreateResponse(response);
        }

        public async Task<FileResponse> GetImage(Guid counterpartyId, ImageSizeQueryModel imageSizeQueryModel,
          ImageResizeOptionsQueryModel imageResizeOptionsQueryModel)
        {
            var response = await _client.GetAsync($"api/counterparties/{counterpartyId}/image" +
                $"?Width={imageSizeQueryModel.Width?.ToString()}" +
                $"&Height={imageSizeQueryModel.Height?.ToString()}" +
                $"&ResizeOption={imageResizeOptionsQueryModel.ResizeOption}" +
                $"&BackgroundColor={imageResizeOptionsQueryModel.BackgroundColor}");

            return await Response.CreateFileResponse(response);
        }

        public async Task<Response> DeleteImage(Guid counterpartyId)
        {
            return await Delete($"{counterpartyId}/image");
        }
    }
}
