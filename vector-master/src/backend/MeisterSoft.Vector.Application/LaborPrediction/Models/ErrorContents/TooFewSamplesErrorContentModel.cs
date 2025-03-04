namespace MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents
{
    //todo: удалить 
    public class TooFewSamplesErrorContentModel : BaseErrorContentModel
    {
        public int ActualCount { get; set; }

        public int RequiredCount { get; set; }
    }
}