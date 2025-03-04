namespace MeisterSoft.Vector.Domain.StageMarks
{
    public class StageMarkStatusTransmission
    {
        public StageMarkStatus From { get; }

        public StageMarkStatus To { get; }

        internal StageMarkStatusTransmission(StageMarkStatus from, StageMarkStatus to)
        {
            From = from;
            To = to;
        }
    }
}
