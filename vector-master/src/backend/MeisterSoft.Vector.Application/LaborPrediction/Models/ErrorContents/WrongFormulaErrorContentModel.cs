using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents
{
    public class WrongFormulaErrorContentModel : BaseErrorContentModel
    {
        public WrongFormulaErrorModel[] Errors { get; set; }

        public class WrongFormulaErrorModel
        {
            public ViewFormulaErrorType Type { get; set; }

            public BaseFormulaErrorContentModel Content { get; set; }
        }
    }
}

