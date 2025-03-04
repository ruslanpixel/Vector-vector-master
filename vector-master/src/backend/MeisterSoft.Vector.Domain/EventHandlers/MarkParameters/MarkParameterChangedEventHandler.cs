using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.MarkParameters;
using MeisterSoft.Vector.Domain.StageMarks;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.MarkParameters
{
    public sealed class MarkParameterChangedEventHandler : IDomainEventHandler<MarkParameterChangedEvent>
    {
        private readonly StageMarkParametersService _stageMarkParametersService;

        public MarkParameterChangedEventHandler(StageMarkParametersService stageMarkParametersService)
        {
            _stageMarkParametersService = stageMarkParametersService;
        }

        public async Task Handle(MarkParameterChangedEvent domainEvent)
        {
            await _stageMarkParametersService
                .ResetParameterForAllStageMarks(domainEvent.MarkId, domainEvent.MarkParameterId);
        }
    }
}
