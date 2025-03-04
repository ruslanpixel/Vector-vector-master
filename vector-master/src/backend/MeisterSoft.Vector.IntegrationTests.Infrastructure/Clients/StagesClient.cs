using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class StagesClient : BaseClient
    {
        public StagesClient(HttpClientFacade client) : base(client, "stages")
        {

        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocuments(Guid stageId)
        {
            return await Get<DocumentInfoModel[]>($"{stageId}/documents");
        }

        public async Task<Response> AttachDocuments(Guid stageId, IEnumerable<Guid> documentIds)
        {
            return await Post($"{stageId}/attach-documents", documentIds);
        }

        public async Task<Response<StageModel>> GetStageById(Guid stageId)
        {
            return await Get<StageModel>($"{stageId}");
        }

        public async Task<Response<StageModel>> CreateStage(Guid projectId, CreateStageModel createStageModel,
            Guid? parentStageId = null)
        {
            if (parentStageId == null)
                return await Post<StageModel>($"?projectId={projectId}", createStageModel);
            else
                return await Post<StageModel>($"?projectId={projectId}&parentStageId={parentStageId}", createStageModel);
        }

        //todo : почему postModel ?
        public async Task<Response> UpdateStage(Guid stageId, CreateStageModel updateStageModel)
        {
            return await Put($"{stageId}", updateStageModel);
        }

        public async Task<Response> DeleteStage(Guid stageId)
        {
            return await Delete($"{stageId}");
        }

        public async Task<Response<StageMarkModel[]>> CreateManyStageMarks(Guid stageId,
            CreateMarkOnStageModel[] createMarksOnStageModels)
        {
            return await Post<StageMarkModel[]>($"{stageId}/marks", createMarksOnStageModels);
        }
    }
}
