using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkParametersService
    {
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly IAggregateSaver _aggregateSaver;

        public StageMarkParametersService(
            IStageMarksRepository stageMarksRepository,
            IAggregateSaver aggregateSaver)
        {
            _stageMarksRepository = stageMarksRepository;
            _aggregateSaver = aggregateSaver;
        }

        public async Task ResetParameterForAllStageMarks(Guid markId, Guid markParameterId)
        {
            await PerformAct(markId, stageMark => stageMark.ResetParameter(markParameterId));
        }

        private async Task PerformAct(Guid markId, Action<StageMark> stageMarkAction)
        {
            var stageMarks = await _stageMarksRepository.GetStageMarksByMark(markId,
                $"{nameof(StageMark.ParameterValues)}");

            foreach (var stageMark in stageMarks)
                stageMarkAction?.Invoke(stageMark);

            await _aggregateSaver.Save(stageMarks);
        }
    }
}
