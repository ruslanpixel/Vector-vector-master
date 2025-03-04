using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;
using System.Linq;
using Xunit;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;

namespace MeisterSoft.Vector.Tests.LaborPrediction.FormulaValidators
{
    public sealed class InvalidCharactersValidatorTests
    {
        private readonly InvalidCharactersValidator validator
            = new InvalidCharactersValidator();

        [Fact]
        public void FormulaDoesNotContainsInvalidCharacters_ErrorIsNull()
        {
            // Arrange
            string formula = "a+b";

            // Act
            var error = validator.GetError(formula);

            // Assert
            Assert.Null(error);
        }

        [Fact]
        public void FormulaContainsInvalidCharacters_ErrorWithExpecetedContent()
        {
            // Arrange
            var invalidCharapter = '!';
            string formula = $"a+b{invalidCharapter}";

            // Act
            var error = validator.GetError(formula);

            // Assert
            Assert.NotNull(error);
            Assert.Equal(ErrorType.InvalidCharacters, error.Type);
            Assert.Single(error.InvalidCharacters);
            Assert.Equal(invalidCharapter, error.InvalidCharacters.First());
        }
    }
}
