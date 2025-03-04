using MeisterSoft.Common.Images.Client;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class CounterpartiesClientExtensions
    {
        public static async Task<Response<CounterpartyModel>> CreateCounterparty(this CounterpartiesClient counterpartiesClient)
        {
            CreateCounterpartyModel createCounterpartyModel = ModelFactory.Create<CreateCounterpartyModel>();

            return await counterpartiesClient.CreateCounterparty(createCounterpartyModel);
        }

        public static async Task<Response> SetImage(this CounterpartiesClient counterpartiesClient,
            CounterpartyModel counterparty, TestFileData testFileData)
        {
            return await counterpartiesClient.SetImage(counterparty.Id, testFileData);
        }

        public static async Task<FileResponse> GetImage(this CounterpartiesClient counterpartiesClient,
            CounterpartyModel counterparty)
        {
            return await GetImage(counterpartiesClient, counterparty.Id);
        }

        public static async Task<FileResponse> GetImage(this CounterpartiesClient counterpartiesClient,
            Guid counterpartyId)
        {
            int? defaultWidth = 100;
            int? defaultHeight = 100;
            string defaultBackgroundColor = "#ffffff";


            ImageSizeQueryModel imageSizeQueryModel = new ImageSizeQueryModel
            {
                Width = defaultWidth,
                Height = defaultHeight
            };

            ImageResizeOptionsQueryModel imageResizeOptionsQueryModel = new ImageResizeOptionsQueryModel
            {
                ResizeOption = default(ImageResizeOption).ToString(),
                BackgroundColor = defaultBackgroundColor
            };

            return await counterpartiesClient.GetImage(counterpartyId, imageSizeQueryModel, imageResizeOptionsQueryModel);
        }

        public static async Task<Response> DeleteImage(this CounterpartiesClient counterpartiesClient,
            CounterpartyModel counterparty)
        {
            return await counterpartiesClient.DeleteImage(counterparty.Id);
        }
    }
}
