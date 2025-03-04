using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkStatusChangeValidator
    {
        private readonly
            Dictionary<StageMarkValidTransmissionsKey, StageMarkStatusValidTransmissionContainer> keyValuePairs;

        public StageMarkStatusChangeValidator()
        {
            keyValuePairs = new Dictionary<StageMarkValidTransmissionsKey, StageMarkStatusValidTransmissionContainer>
            {
                [StageMarkValidTransmissionsKey.TeamleaderFlow] = new StageMarkStatusValidTransmissionContainer(new[]
                {
                    new StageMarkStatusTransmission(StageMarkStatus.New, StageMarkStatus.InProgress),
                    new StageMarkStatusTransmission(StageMarkStatus.InProgress, StageMarkStatus.New),
                    new StageMarkStatusTransmission(StageMarkStatus.InProgress, StageMarkStatus.Done)
                }),
                [StageMarkValidTransmissionsKey.ProjectManagerFlow] = new StageMarkStatusValidTransmissionContainer(new[]
                {
                    new StageMarkStatusTransmission(StageMarkStatus.New, StageMarkStatus.InProgress),
                    new StageMarkStatusTransmission(StageMarkStatus.InProgress, StageMarkStatus.New),
                    new StageMarkStatusTransmission(StageMarkStatus.InProgress, StageMarkStatus.Done),
                    new StageMarkStatusTransmission(StageMarkStatus.Done, StageMarkStatus.InProgress),
                    new StageMarkStatusTransmission(StageMarkStatus.Done, StageMarkStatus.New)
                }),
            };
        }

        public StageMarkStatusValidTransmissionContainer this[StageMarkValidTransmissionsKey key]
        {
            get
            {
                return keyValuePairs[key];
            }
        }
    }
}
