using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EconomicInformation.Models;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Storages
{
    public sealed class ProjectEconomicInfoStorage : IProjectEconomicInfoStorage
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IGetByIdQuery _getByIdQuery;

        public ProjectEconomicInfoStorage(
            IMemoryCache memoryCache,
            IGetByIdQuery getByIdQuery)
        {
            _memoryCache = memoryCache;
            _getByIdQuery = getByIdQuery;
        }

        public async Task<ProjectEconomicInfoModel> GetProject(Guid projectId)
        {
            if (_memoryCache.TryGetValue(GetKey(projectId), out object value))
            {
                if (value is string serializedProject)
                    return JsonConvert.DeserializeObject<ProjectEconomicInfoModel>(serializedProject);
            }

            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId,
                $"{nameof(Project.Stages)}.{nameof(Stage.Incomes)}",
                $"{nameof(Project.Stages)}.{nameof(Stage.Expenses)}");

            var projectEconomicInfoModel = new ProjectEconomicInfoModel(project);

            await SaveProject(projectEconomicInfoModel);

            return projectEconomicInfoModel;
        }

        public async Task SaveProject(ProjectEconomicInfoModel project)
        {
            string serializedProject = JsonConvert.SerializeObject(project);
            _memoryCache.Set(GetKey(project.ProjectId), serializedProject);
            await Task.CompletedTask;
        }

        private string GetKey(Guid projectId)
        {
            return $"economic-data-project-{projectId.ToString()}";
        }
    }
}
