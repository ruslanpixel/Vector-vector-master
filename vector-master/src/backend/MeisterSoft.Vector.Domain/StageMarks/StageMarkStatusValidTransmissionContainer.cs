using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.StageMarks
{

    public sealed class StageMarkStatusValidTransmissionContainer
    {
        private readonly IEnumerable<StageMarkStatusTransmission> _transmissions;

        internal StageMarkStatusValidTransmissionContainer(IEnumerable<StageMarkStatusTransmission> transmissions)
        {
            _transmissions = transmissions;
        }

        public bool IsValidTransmission(StageMarkStatus from, StageMarkStatus to)
        {
            return _transmissions.Any(transmission => transmission.From == from && transmission.To == to);
        }
    }
}
