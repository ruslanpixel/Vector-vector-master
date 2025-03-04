using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarksServiceValidator
    {
        public const string InvalidParameterValues = "Invalid parameter value(s)";
        public const string CannotChangeStatusMessage = "Cannot change status.";

        private StageMarksService _stageMarksService;

        public StageMarksServiceValidator(StageMarksService stageMarksService)
        {
            _stageMarksService = stageMarksService;
        }

        public async Task ValidParametersValues(Guid markId,
            (Guid markParameterId, int? value)[] markParameterValueTuples)
        {
            var stageMarkParameterValueValidators = await _stageMarksService
                .StageMarkParameterValueValidatorsFactory.GetStageMarkParameterValueValidators(markId);

            foreach (var (markParameterId, value) in markParameterValueTuples)
            {
                if (stageMarkParameterValueValidators[markParameterId]
                    .IsValid(value) == false)
                    throw new BadRequestException(InvalidParameterValues);
            }
        }

        public void ValidStatusTransmission(StageMark stageMark, StageMarkStatus newStageMarkStatus,
            StageMarkValidTransmissionsKey stageMarkValidTransmissionsKey)
        {
            var oldStageMarkStatus = stageMark.Status;

            bool isValidStatusChange =
                _stageMarksService.StageMarkStatusChangeValidator[stageMarkValidTransmissionsKey]
                .IsValidTransmission(oldStageMarkStatus, newStageMarkStatus);

            if (isValidStatusChange == false)
                throw new BadRequestException(CannotChangeStatusMessage);
        }
    }
}
