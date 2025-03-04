using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarksService
    {
        public StageMarkParameterValueValidatorsFactory StageMarkParameterValueValidatorsFactory { get; }
        public StageMarkStatusChangeValidator StageMarkStatusChangeValidator { get; }

        public StageMarksService(StageMarkStatusChangeValidator stageMarkStatusChangeValidator,
            StageMarkParameterValueValidatorsFactory stageMarkParameterValueValidatorsFactory)
        {
            StageMarkStatusChangeValidator = stageMarkStatusChangeValidator;
            StageMarkParameterValueValidatorsFactory = stageMarkParameterValueValidatorsFactory;
        }

        public void SetStageMarkStatus(StageMark stageMark, StageMarkStatus newStageMarkStatus,
            StageMarkValidTransmissionsKey stageMarkValidTransmissionsKey)
        {
            this.Validate().ValidStatusTransmission(stageMark, newStageMarkStatus, stageMarkValidTransmissionsKey);

            stageMark.SetStatus(newStageMarkStatus);
        }

        public async Task SetValues(StageMark stageMark, (Guid markParameterId, int? value)[] markParameterValueTuples, 
            Guid markId)
        {
            await this.Validate().ValidParametersValues(markId, markParameterValueTuples);

            stageMark.SetValues(markParameterValueTuples);
        }

        public void SetLabor(StageMark stageMark, decimal labor)
        {
            stageMark.SetLabor(labor);
        }

        //todo: убрать после рефакторинга CreateManyStageMarksOnStageCommand
        public async Task ValidateValues(Guid markId, (Guid markParameterId, int? value)[] markParameterValueTuples)
        {
            await this.Validate().ValidParametersValues(markId, markParameterValueTuples);
        }
    }
}
