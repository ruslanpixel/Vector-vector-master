using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class StageMarksClient : BaseClient
    {
        public StageMarksClient(HttpClientFacade client) : base(client, "stagemarks")
        {

        }

        public async Task<Response<StageMarkModel>> GetStageMarkById(Guid stageMarkId)
        {
            return await Get<StageMarkModel>($"{stageMarkId}");
        }

        public async Task<Response> UpdateStageMark(Guid stageMarkId, UpdateStageMaskModel updateStageMaskModel)
        {
            return await Put($"{stageMarkId}", updateStageMaskModel);
        }

        public async Task<Response> DeleteStageMark(Guid stageMarkId)
        {
            return await Delete($"{stageMarkId}");
        }

        public async Task<Response> SetStatus(Guid stageMarkId, SetStageMarkStatusModel setStageMarkStatusModel)
        {
            return await Post($"{stageMarkId}/status", setStageMarkStatusModel);
        }

        public async Task<Response> SetParameterValues(Guid stageMarkId, ParameterValuesModel parameterValuesModel)
        {
            return await Put($"{stageMarkId}/parameter-values", parameterValuesModel);
        }

        public async Task<Response<ParameterValuesModel>> GetParameterValues(Guid stageMarkId)
        {
            return await Get<ParameterValuesModel>($"{stageMarkId}/parameter-values");
        }
    }
}
