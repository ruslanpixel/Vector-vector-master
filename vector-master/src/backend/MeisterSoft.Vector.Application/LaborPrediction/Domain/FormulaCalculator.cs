using Flee.PublicTypes;
using MeisterSoft.Common.Extensions;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public sealed class FormulaCalculator : IFormulaCalculator
    {
        private class FormulaEvaluateContext
        {
            private readonly ExpressionContext context;
            private readonly string formula;

            public FormulaEvaluateContext(string formula, IReadOnlyCollection<string> variableNames)
            {
                context = new ExpressionContext();
                context.Options.ParseCulture = CultureInfo.InvariantCulture;
                context.Options.Checked = false;
                context.Options.IntegersAsDoubles = true;

                foreach (var variableName in variableNames)
                    context.Variables.DefineVariable(variableName, typeof(double));

                this.formula = formula;
            }

            public void Compile()
            {
                context.CompileGeneric<double>(formula);
            }

            public double Evaluate(IReadOnlyDictionary<string, int> variableValuesByNames)
            {
                var genericExpression = context.CompileGeneric<double>(formula);

                foreach (var variableValueByName in variableValuesByNames)
                    context.Variables[variableValueByName.Key] = (double)variableValueByName.Value;

                return genericExpression.Evaluate();
            }
        }

        public bool CanBeParse(string formula, IReadOnlyCollection<string> variableNames, 
            out string message)
        {
            var formulaEvaluateContext = new FormulaEvaluateContext(formula, variableNames);
            
            try
            {
                formulaEvaluateContext.Compile();
            }
            catch (ExpressionCompileException ex)
            {
                message = ex.Message;
                return false;
            }

            message = null;
            return true;
        }

        public double Calculate(string formula, Dictionary<string, int> variableValuesByNames)
        {
            var variableNames = variableValuesByNames
                .Select(kvp => kvp.Key)
                .ToArray();

            var formulaEvaluateContext = new FormulaEvaluateContext(formula, variableNames);

            return formulaEvaluateContext.Evaluate(variableValuesByNames);
        }

        public bool CanBeCalculate(string formula, Dictionary<string, int> variableValuesByNames,
            out CannotCalculateFormulaReason reason)
        {
            try
            {
                var result = Calculate(formula, variableValuesByNames);

                if (double.IsNaN(result))
                {
                    reason = CannotCalculateFormulaReason.IsNaN;
                    return false;
                }

                if (double.IsInfinity(result))
                {
                    reason = CannotCalculateFormulaReason.IsInfinity;
                    return false;
                }
            }
            catch (DivideByZeroException)
            {
                reason = CannotCalculateFormulaReason.DivisionByZero;
                return false;
            }
            catch (Exception ex)
            {
                reason = CannotCalculateFormulaReason.Other;

                var variablesWithValuesAsString = string.Join(',',
                    variableValuesByNames.Select(a => $"{a.Key}={a.Value}"));
                Log.Error(ex, $"Calculate formula unknown error. formula: '{formula}'; " +
                    $"variables: '{variablesWithValuesAsString}'");

                return false;
            }

            reason = default;
            return true;
        }
    }
}
