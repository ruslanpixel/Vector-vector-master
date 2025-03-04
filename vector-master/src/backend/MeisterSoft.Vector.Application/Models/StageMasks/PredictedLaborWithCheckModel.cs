using MeisterSoft.Vector.Application.LaborPrediction.Models;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class PredictedLaborWithCheckModel
    {
        public int? PredictedLabor { get; set; }

        public ViewErrorType[] ErrorTypes { get; set; }
    }
}
