using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Stages
{
    public sealed class GetEconomicDataByStageQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IProjectEconomicInfoStorage _projectEconomicInfoStorage;

        public GetEconomicDataByStageQuery(
            AccessToProjectChecker accessToProjectChecker,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery,
            IProjectEconomicInfoStorage projectEconomicInfoStorage)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
            _projectEconomicInfoStorage = projectEconomicInfoStorage;
        }
        
        public async Task<StageEconomicData> ExecuteAsync(Guid stageId)
        {
            if (await _existsQuery.ExecuteAsync<Stage>(stageId) == false)
                throw new EntityNotFoundException<Stage>(stageId);

            Guid projectId = await GetProjectIdByStageId(stageId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            var project = await _projectEconomicInfoStorage.GetProject(projectId);

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
                throw new Exception("For some reason does not contain a stage");

            return new StageEconomicData(stage);
        }

        //todo: вынести в репозиторий
        private async Task<Guid> GetProjectIdByStageId(Guid stageId)
        {
            return await _getQueryableQuery.Execute<Stage>()
               .Where(s => s.Id == stageId)
               .Select(s => s.ProjectId)
               .FirstOrDefaultAsync();
        }
    }
}
