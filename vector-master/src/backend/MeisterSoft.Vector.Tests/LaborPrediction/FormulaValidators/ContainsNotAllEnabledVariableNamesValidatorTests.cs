using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;

namespace MeisterSoft.Vector.Tests.LaborPrediction.FormulaValidators
{
    public sealed class ContainsNotAllEnabledVariableNamesValidatorTests
    {
        private readonly ContainsNotAllEnabledVariableNamesValidator validator
            = new ContainsNotAllEnabledVariableNamesValidator();

        [Fact]
        public void FormulaContainsAllVariables_ErrorIsNull()
        {
            // Arrange
            string formula = "a+b";
            var variableNames = new List<string>
            {
                "a",
                "b"
            };

            // Act
            var error = validator.GetError(formula, variableNames);

            // Assert
            Assert.Null(error);
        }

        [Fact]
        public void FormulaContainsNotAllVariables_ErrorWithExpecetedContent()
        {
            // Arrange
            string formula = "a";
            var variableNames = new List<string>
            {
                "a",
                "b"
            };

            // Act
            var error = validator.GetError(formula, variableNames);

            // Assert
            Assert.NotNull(error);
            Assert.Equal(ErrorType.ContainsNotAllEnabledVariableNames, error.Type);

            Assert.Single(error.RequiredVariableNames);
            Assert.Equal("b", error.RequiredVariableNames.First());
        }
    }
}
