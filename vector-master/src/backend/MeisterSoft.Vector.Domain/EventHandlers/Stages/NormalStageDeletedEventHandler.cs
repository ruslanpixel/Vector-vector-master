using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Stages
{
    public sealed class NormalStageDeletedEventHandler : IDomainEventHandler<NormalStageDeletedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public NormalStageDeletedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(NormalStageDeletedEvent domainEvent)
        {
            await _projectEconomicInfoService.DeleteStageFromProject(
             domainEvent.ProjectId,
             domainEvent.StageId);
        }
    }
}
