using MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models
{
    public class CheckErrorModel
    {
        public ViewErrorType Type { get; set; }

        public BaseErrorContentModel Content { get; set; }
    }
}