using MeisterSoft.Vector.The1c.Api.Models;
using Microsoft.OData.Edm;
using Simple.OData.Client;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class ConnectionTester
    {
        private readonly IZupClientFactory _zupClientFactory;

        public ConnectionTester(
            IZupClientFactory zupClientFactory)
        {
            _zupClientFactory = zupClientFactory;
        }

        public async Task<TestConnectionResultModel> TestConnection(ZupSettingsModel zupSettingsModel)
        {
            var zupClient = _zupClientFactory.Create(zupSettingsModel);

            IZupMetadata metadata = null;

            bool isSuccessfulGetMetadata = false;
            bool isSuccessfulGetAnyRequest = false;

            ConnectionError? error = null;
            string additionalInfo = null;

            try
            {
                metadata = await zupClient.GetMetadata();
                isSuccessfulGetMetadata = true;

                // Делаем любой запрос потому что Simple.Odata.Client кеширует метадату 
                await zupClient.GetAnyRequest();
                isSuccessfulGetAnyRequest = true;
            }
            catch (WebRequestException ex)
            {
                switch (ex.Code)
                {
                    case HttpStatusCode.Unauthorized: error = ConnectionError.InvalidCredentials; break;
                    case HttpStatusCode.NotFound: error = ConnectionError.MetadataNotFound; break;
                    default: error = ConnectionError.ServerError; break;
                }
                additionalInfo = ex.Message;
            }
            catch (HttpRequestException ex)
            {
                error = ConnectionError.ServerError;
                additionalInfo = ex.Message;
            }

            if (isSuccessfulGetMetadata == false || isSuccessfulGetAnyRequest == false)
            {
                return new TestConnectionResultModel
                {
                    IsSuccessful = false,
                    Error = error,
                    AdditionalInfo = additionalInfo
                };
            }

            bool isSuccessfulValidateMetadata = false;
            try
            {
                metadata.Validate();
                isSuccessfulValidateMetadata = true;

            }
            catch (InvalidMetadataException ex)
            {
                error = ConnectionError.InvalidMetadata;
                additionalInfo = ex.AdditionalInfo;
            }

            return new TestConnectionResultModel
            {
                IsSuccessful = isSuccessfulValidateMetadata,
                Error = error,
                AdditionalInfo = additionalInfo
            };
        }
    }
}
