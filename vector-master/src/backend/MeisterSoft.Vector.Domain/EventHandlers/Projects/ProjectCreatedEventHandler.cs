using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Projects;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Projects
{
    public sealed class ProjectCreatedEventHandler : IDomainEventHandler<ProjectCreatedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public ProjectCreatedEventHandler(
            IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(ProjectCreatedEvent domainEvent)
        {
            await _projectEconomicInfoService.AddProject(
                domainEvent.ProjectId,
                domainEvent.TotalCostOfContractWithoutVac);
        }
    }
}
