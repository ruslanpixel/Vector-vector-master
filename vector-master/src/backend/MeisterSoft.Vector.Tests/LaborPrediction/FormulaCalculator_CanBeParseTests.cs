using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using Xunit;

namespace MeisterSoft.Vector.Tests.LaborPrediction
{
    public sealed class FormulaCalculator_CanBeParseTests
    {
        private readonly FormulaCalculator formulaCalculator = new FormulaCalculator();

        [Fact]
        public void ValidFormula_Parsed()
        {
            // Arrange
            var formula = "a*b+b/a";
            var variableNames = new[] { "a", "b" };

            // Act
            var canBeParsed = formulaCalculator.CanBeParse(formula, variableNames, out var message);

            // Assert
            Assert.True(canBeParsed);
            Assert.Null(message);
        }

        [Theory]
        [InlineData("a///b")]
        [InlineData("a+b+c")]
        [InlineData("a-((b+c)")]
        public void InvalidFormula_NotParsed(string formula)
        {
            // Arrange
            var variableNames = new[] { "a", "b" };

            // Act
            var canBeParsed = formulaCalculator.CanBeParse(formula, variableNames, out var message);

            // Assert
            Assert.False(canBeParsed);
            Assert.NotNull(message);
        }

        [Theory]
        [InlineData("+")]
        [InlineData("-")]
        [InlineData("*")]
        [InlineData("/")]
        [InlineData("^")]
        public void FormulaHasBinarOperation_Parsed(string binarOperation)
        {
            // Arrange
            var formula = $"a{binarOperation}b";
            var variableNames = new[] { "a", "b" };

            // Act
            var canBeParsed = formulaCalculator.CanBeParse(formula, variableNames, out var message);

            // Assert
            Assert.True(canBeParsed);
            Assert.Null(message);
        }

        [Fact]
        public void FormulaHasBrackets_Parsed()
        {
            // Arrange
            var formula = "a*(a+b)";
            var variableNames = new[] { "a", "b" };

            // Act
            var canBeParsed = formulaCalculator.CanBeParse(formula, variableNames, out var message);

            // Assert
            Assert.True(canBeParsed);
            Assert.Null(message);
        }


        [Fact]
        public void FormulaHasUnarMinus_Parsed()
        {
            // Arrange
            var formula = "-a+b";
            var variableNames = new[] { "a", "b" };

            // Act
            var canBeParsed = formulaCalculator.CanBeParse(formula, variableNames, out var message);

            // Assert
            Assert.True(canBeParsed);
            Assert.Null(message);
        }
    }
}
