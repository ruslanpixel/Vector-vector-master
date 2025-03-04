using MeisterSoft.Vector.The1c.Api.Models;
using Microsoft.Data.Edm;
using Serilog;
using Simple.OData.Client;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    //todo: реализовать проброску httpClient из Factory
    public class ZupClient : IZupClient
    {
        private readonly ODataClient client;

        public ZupClient(ZupSettingsModel zupSettingsModel)
        {
            if (zupSettingsModel.Url == null)
                throw new ArgumentNullException(nameof(zupSettingsModel.Url));

            if (zupSettingsModel.Name == null)
                throw new ArgumentNullException(nameof(zupSettingsModel.Name));

            UriBuilder uriBuilder = new UriBuilder(zupSettingsModel.Url);
            uriBuilder.Path += $"{zupSettingsModel.Name}/odata/standard.odata";

            Log.Information($"Full url to 1C Zup: {uriBuilder.Uri}");

            var oDataClientSettings = new ODataClientSettings
            {
                BaseUri = uriBuilder.Uri,
                Credentials = new NetworkCredential
                {
                    UserName = zupSettingsModel.Login,
                    Password = zupSettingsModel.Password
                }
            };

            client = new ODataClient(oDataClientSettings);
        }

        public async Task<IEnumerable<CounterpartyEntry>> GetAllCounterpartiesAsync()
        {
            return await client.For<CounterpartyEntry>("Catalog_Контрагенты").FindEntriesAsync();
        }

        public async Task<IZupMetadata> GetMetadata()
        {
            var edmModel = await client.GetMetadataAsync<IEdmModel>();

            return new ZupMetadata(edmModel);
        }

        public async Task GetAnyRequest()
        {
            await client.For("Catalog_Контрагенты").Count().FindScalarAsync<uint>();
        }
    }
}
