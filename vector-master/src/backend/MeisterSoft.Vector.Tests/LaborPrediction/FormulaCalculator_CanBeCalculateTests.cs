using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using System.Collections.Generic;
using Xunit;

namespace MeisterSoft.Vector.Tests.LaborPrediction
{
    public sealed class FormulaCalculator_CanBeCalculateTests
    {
        private readonly FormulaCalculator formulaCalculator = new FormulaCalculator();

        [Fact]
        public void ValidFormulaForArguments_True()
        {
            // Arrange
            var formula = "a+b";
            var variableValuesByNames = new Dictionary<string, int>
            {
                ["a"] = 5,
                ["b"] = 3
            };

            // Act
            var canBeCalculated = formulaCalculator.CanBeCalculate(formula, variableValuesByNames, out var reason);

            // Assert
            Assert.True(canBeCalculated);
            Assert.Equal(default, reason);
        }

        [Fact]
        public void ResultIsNotNumber_FalseWithExpectedReason()
        {
            // Arrange
            var formula = "(-3)^(1/2)";
            var variableValuesByNames = new Dictionary<string, int>
            {
                ["a"] = -3
            };

            // Act
            var canBeCalculated = formulaCalculator.CanBeCalculate(formula, variableValuesByNames, out var reason);

            // Assert
            Assert.False(canBeCalculated);
            Assert.Equal(CannotCalculateFormulaReason.IsNaN, reason);
        }

        [Fact]
        public void InFormulaDivisionByZero_FalseWithExpectedReason()
        {
            // Arrange
            var formula = "a/b";
            var variableValuesByNames = new Dictionary<string, int>
            {
                ["a"] = 25,
                ["b"] = 0
            };

            // Act
            var canBeCalculated = formulaCalculator.CanBeCalculate(formula, variableValuesByNames, out var reason);

            // Assert
            Assert.False(canBeCalculated);
            Assert.Equal(CannotCalculateFormulaReason.IsInfinity, reason);
        }

        [Fact]
        public void InFormulaIsInfinity_FalseWithExpectedReason()
        {
            // Arrange
            var formula = "a^b";
            var variableValuesByNames = new Dictionary<string, int>
            {
                ["a"] = int.MaxValue,
                ["b"] = int.MaxValue
            };

            // Act
            var canBeCalculated = formulaCalculator.CanBeCalculate(formula, variableValuesByNames, out var reason);

            // Assert
            Assert.False(canBeCalculated);
            Assert.Equal(CannotCalculateFormulaReason.IsInfinity, reason);
        }
    }
}
