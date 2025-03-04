using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using System.Collections.Generic;
using Xunit;

namespace MeisterSoft.Vector.Tests.LaborPrediction
{
    public sealed class FormulaCalculator_CalculateTests
    {
        private readonly FormulaCalculator formulaCalculator = new FormulaCalculator();

        [Fact]
        public void ValidFormulaForArguments_ResultEqualToExpected()
        {
            // Arrange
            var expectedResult = 8;

            var formula = "a+b";
            var variableValuesByNames = new Dictionary<string, int>
            {
                ["a"] = 5,
                ["b"] = 3
            };

            // Act
            var result = formulaCalculator.Calculate(formula, variableValuesByNames);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
