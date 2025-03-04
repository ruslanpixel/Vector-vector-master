using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;

namespace MeisterSoft.Vector.Tests.LaborPrediction.FormulaValidators
{
    public sealed class ContainsNonexistentVariableNamesValidatorTests
    {
        private readonly ContainsNonexistentVariableNamesValidator validator
            = new ContainsNonexistentVariableNamesValidator();

        [Fact]
        public void FormulaDoesNotContainsNonexistentVariableNames_ErrorIsNull()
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
        public void FormulaContainsNonexistentVariableNames_ErrorWithExpecetedContent()
        {
            // Arrange
            string nonexistentVariableName = "c";
            string formula = $"a+b+{nonexistentVariableName}";
            var variableNames = new List<string>
            {
                "a",
                "b"
            };

            // Act
            var error = validator.GetError(formula, variableNames);

            // Assert
            Assert.NotNull(error);
            Assert.Equal(ErrorType.ContainsNonexistentVariableNames, error.Type);

            Assert.Single(error.NonexistentVariableNames);
            Assert.Equal(nonexistentVariableName, error.NonexistentVariableNames.First());
        }

        [Fact]
        public void FormulaContainsDublicateVariableNames_ErrorIsNull()
        {
            // Arrange
            string formula = $"a+a";
            var variableNames = new List<string>
            {
                "a"
            };

            // Act
            var error = validator.GetError(formula, variableNames);

            // Assert
            Assert.Null(error);
        }
    }
}
