using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class StageMarksClientExtensions
    {
        public static async Task<Response> AttachTeams(this StageMarksClient stageMarksClient, Guid stageMarkId,
            IEnumerable<Guid> teamIdsToAttach)
        {
            var allTeamIds = await stageMarksClient.GetTeams(stageMarkId);
            var teamIdsToUpdate = allTeamIds.Union(teamIdsToAttach).ToArray();

            return await stageMarksClient.UpdateTeams(stageMarkId, teamIdsToUpdate);
        }

        public static async Task<Response> DetachTeams(this StageMarksClient stageMarksClient, Guid stageMarkId,
            IEnumerable<Guid> teamIdsToDetach)
        {
            var allTeamIds = await stageMarksClient.GetTeams(stageMarkId);
            var teamIdsToUpdate = allTeamIds.Except(teamIdsToDetach).ToArray();

            return await stageMarksClient.UpdateTeams(stageMarkId, teamIdsToUpdate);
        }

        public static async Task<Guid[]> GetTeams(this StageMarksClient stageMarksClient, Guid stageMarkId)
        {
            var stageMark = await stageMarksClient.GetStageMarkById(stageMarkId).Value();

            return stageMark.TeamIds.ToArray();
        }

        public static async Task<Response> UpdateTeams(this StageMarksClient stageMarksClient, Guid stageMarkId,
            IEnumerable<Guid> teamIds)
        {
            var stageMark = await stageMarksClient.GetStageMarkById(stageMarkId).Value();

            var stageMarkToUpdate = stageMark.ToUpdate();
            stageMarkToUpdate.TeamIds = teamIds.ToArray();

            return await stageMarksClient.UpdateStageMark(stageMarkId, stageMarkToUpdate);
        }

        public static async Task<Response> SetStatus(this StageMarksClient stageMarksClient, Guid stageMarkId,
            StageMarkStatus newStageMarkStatus)
        {
            var setStageMarkStatusModel = new SetStageMarkStatusModel
            {
                NewStageMarkStatus = newStageMarkStatus
            };

            return await stageMarksClient.SetStatus(stageMarkId, setStageMarkStatusModel);
        }

        public static async Task<Response> SetStatus(this StageMarksClient stageMarksClient, 
            StageMarkModel stageMark,
            StageMarkStatus newStageMarkStatus)
        {
            return await SetStatus(stageMarksClient, stageMark.Id, newStageMarkStatus);
        }

        public static async Task<Response> SetParameterValues(this StageMarksClient stageMarksClient, 
            StageMarkModel stageMark,
            MarkParameterModel markParameter, int? value)
        {
            ParameterValuesModel parameterValuesModel = new ParameterValuesModel
            {
                Values = new ParameterValueModel[]
                {
                  new ParameterValueModel
                  {
                        MarkParameterId = markParameter.Id,
                        Value = value
                  }
                }
            };

            return await stageMarksClient.SetParameterValues(stageMark.Id, parameterValuesModel);
        }

        public static async Task<Response> SetParameterValues(this StageMarksClient stageMarksClient, 
            StageMarkModel stageMark,
            params ParameterValueModel[] parameterValues)
        {
            ParameterValuesModel parameterValuesModel = new ParameterValuesModel
            {
                Values = parameterValues
            };

            return await stageMarksClient.SetParameterValues(stageMark.Id, parameterValuesModel);
        }
    }
}
