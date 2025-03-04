using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EconomicInformation.Models;
using MeisterSoft.Vector.Infrastructure.HubProviders;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class ProjectEconomicInfoNotifyService : IProjectEconomicInfoNotifyService
    {
        private readonly IProjectsHubProvider _projectsHubProvider;
        private readonly IStagesHubProvider _stagesHubProvider;

        public ProjectEconomicInfoNotifyService(
            IProjectsHubProvider projectsHubProvider,
            IStagesHubProvider stagesHubProvider)
        {
            _projectsHubProvider = projectsHubProvider;
            _stagesHubProvider = stagesHubProvider;
        }

        public async Task ProjectChanged(ProjectEconomicInfoModel project)
        {
            var projectEconomicData = new ProjectEconomicData(project);
            await _projectsHubProvider.Notify(project.ProjectId, projectEconomicData);
        }

        public async Task StageChanged(StageEconomicInfoModel stage)
        {
            var stageEconomicData = new StageEconomicData(stage);
            await _stagesHubProvider.Notify(stage.StageId, stageEconomicData);
        }
    }
}
