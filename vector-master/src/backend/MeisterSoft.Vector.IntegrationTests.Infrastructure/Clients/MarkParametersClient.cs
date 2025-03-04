using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class MarkParametersClient : BaseClient
    {
        public MarkParametersClient(HttpClientFacade client) : base(client, "markParameters")
        {

        }

        public async Task<Response<MarkParameterModel>> GetMarkParameterById(Guid markParameterId)
        {
            return await Get<MarkParameterModel>($"{markParameterId}");
        }

        public async Task<Response<MarkParameterModel>> CreateMarkParameter(
            CreateMarkParameterModel createMarkParameterModel)
        {
            return await Post<MarkParameterModel>($"", createMarkParameterModel);
        }

        public async Task<Response> UpdateMarkParameter(Guid markParameterId,
            UpdateMarkParameterModel updateMarkParameterModel, bool resetValues = true)
        {
            return await Put($"{markParameterId}?resetValues={resetValues}", updateMarkParameterModel);
        }

        public async Task<Response> DeleteMarkParameter(Guid markParameterId)
        {
            return await Delete($"{markParameterId}");
        }

        public async Task<Response> SetEnabled(Guid markParameterId, SetEnabledModel setEnabledModel)
        {
            return await Post($"{markParameterId}/enabled", setEnabledModel);
        }
    }
}
