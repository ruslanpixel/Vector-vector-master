using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public sealed class GetEconomicDataByProjectQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IProjectEconomicInfoStorage _projectEconomicInfoStorage;

        public GetEconomicDataByProjectQuery(
            IExistsQuery existsQuery,
            IProjectEconomicInfoStorage projectEconomicInfoStorage)
        {
            _existsQuery = existsQuery;
            _projectEconomicInfoStorage = projectEconomicInfoStorage;
        }

        public async Task<ProjectEconomicData> ExecuteAsync(Guid projectId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            var project = await _projectEconomicInfoStorage.GetProject(projectId);

            return new ProjectEconomicData(project);
        }
    }
}
