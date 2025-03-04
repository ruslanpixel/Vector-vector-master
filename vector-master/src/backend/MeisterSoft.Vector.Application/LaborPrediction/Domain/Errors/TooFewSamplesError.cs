namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class TooFewSamplesError : Error
    {
        public override ErrorType Type => ErrorType.TooFewSamples;

        public int ActualCount { get; set; }

        public int RequiredCount { get; set; }
    }
}
