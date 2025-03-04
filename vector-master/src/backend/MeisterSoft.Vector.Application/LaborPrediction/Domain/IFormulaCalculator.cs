using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public interface IFormulaCalculator
    {
        double Calculate(string formula, Dictionary<string, int> variableValuesByNames);
        bool CanBeCalculate(string formula, Dictionary<string, int> variableValuesByNames, out CannotCalculateFormulaReason reason);
        bool CanBeParse(string formula, IReadOnlyCollection<string> variableNames, out string message);
    }
}