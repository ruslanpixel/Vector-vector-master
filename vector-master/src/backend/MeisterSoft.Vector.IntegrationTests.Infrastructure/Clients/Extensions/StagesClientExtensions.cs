using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class StagesClientExtensions
    {
        public static async Task<Response<StageModel>> CreateStage(this StagesClient stagesClient,
            Guid projectId, Guid? parentStageId = null)
        {
            var stage = ModelFactory.Create<CreateStageModel>();

            return await stagesClient.CreateStage(projectId, stage, parentStageId);
        }

        public static async Task<Response<StageModel>> CreateStage(this StagesClient stagesClient,
            ProjectGetModel project, StageModel parentStage = null)
        {
            return await CreateStage(stagesClient, project.Id, parentStage?.Id);
        }

        public static async Task<Response<StageMarkModel>> CreateStageMark(this StagesClient stagesClient,
            Guid stageId, Guid markId, DateTime? start = null, DateTime? end = null, string description = null, 
            params ParameterValueModel[] parameterValues)
        {
            var createMarksOnStageModel = new CreateMarkOnStageModel
            {
                MarkId = markId,
                Description = description,
                DateRange = new DateRangeModel
                {
                    Start = start ?? ModelFactory.DefaultStartDate,
                    End = end ?? ModelFactory.DefaultEndDate
                },
                DocumentIds = new Guid[0]
            };

            createMarksOnStageModel.Values = parameterValues;

            var response = await stagesClient.CreateManyStageMarks(stageId, new[] { createMarksOnStageModel });

            return new Response<StageMarkModel>(response.Value?.FirstOrDefault(), response.Content, response.Code);
        }

        public static async Task<Response<StageMarkModel>> CreateStageMark(this StagesClient stagesClient,
            StageModel stage, MarkModel mark)
        {
            return await stagesClient.CreateStageMark(stage.Id, mark.Id);
        }
    }
}
