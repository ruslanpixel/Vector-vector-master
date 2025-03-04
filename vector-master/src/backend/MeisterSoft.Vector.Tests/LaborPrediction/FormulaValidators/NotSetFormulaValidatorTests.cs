using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using Xunit;

namespace MeisterSoft.Vector.Tests.LaborPrediction.FormulaValidators
{
    public sealed class NotSetFormulaValidatorTests
    {
        private readonly NotSetFormulaValidator validator = new NotSetFormulaValidator();

        [Fact]
        public void FormulaSet_ErrorIsNull()
        {
            // Arrange
            string formula = "a+b";

            // Act
            var error = validator.GetError(formula);

            // Assert
            Assert.Null(error);
        }

        [Fact]
        public void FormulaIsNull_ErrorWithExpecetedContent()
        {
            // Arrange
            string formula = null;

            // Act
            var error = validator.GetError(formula);

            // Assert
            AssertNotSetFormulaError(error);
        }

        [Fact]
        public void FormulaIsEmpty_ErrorWithExpecetedContent()
        {
            // Arrange
            string formula = string.Empty;

            // Act
            var error = validator.GetError(formula);

            // Assert
            AssertNotSetFormulaError(error);
        }

        [Fact]
        public void FormulaHasOnlyWiteSpace_ErrorWithExpecetedContent()
        {
            // Arrange
            string formula = " ";

            // Act
            var error = validator.GetError(formula);

            // Assert
            AssertNotSetFormulaError(error);
        }

        private static void AssertNotSetFormulaError(NotSetFormulaError error)
        {
            Assert.NotNull(error);
        }
    }
}
