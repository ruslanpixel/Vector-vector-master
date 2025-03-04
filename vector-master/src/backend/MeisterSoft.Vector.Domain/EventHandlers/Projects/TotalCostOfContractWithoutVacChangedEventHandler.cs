using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Projects
{
    public sealed class TotalCostOfContractWithoutVacChangedEventHandler :
        IDomainEventHandler<TotalCostOfContractWithoutVacChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public TotalCostOfContractWithoutVacChangedEventHandler(
            IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(TotalCostOfContractWithoutVacChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.ChangeTotalCostOfContractWithoutVac(
                domainEvent.ProjectId, 
                domainEvent.TotalCostOfContractWithoutVac);
        }
    }
}
