using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.Tests.LaborPrediction
{
    public sealed class SdcaRegressionServiceTests
    {
        private readonly SdcaRegressionService regressionService = new SdcaRegressionService();
        private readonly ITestOutputHelper _testOutputHelper;

        public SdcaRegressionServiceTests(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        [Fact]
        public void ValuesLengthIsSingle_LinearPoints_MethodPredictDoesNotThrownAnyExcepction()
        {
            // Arrange
            const float min = 1f;
            const float max = 3f;

            float[] values = new List<float> { 2 }.ToArray();
            var samples = new List<(float[] values, float result)>
            {
                ( new float[] { min }, min ),
                ( new float[] { max }, max )
            };

            // Act
            bool exceptionWasThrown = false;
            try
            {
                var result = regressionService.Predict(values, samples);
                _testOutputHelper.WriteLine($"result: {result}");
            }
            catch (Exception ex)
            {
                exceptionWasThrown = true;
                _testOutputHelper.WriteLine(ex.ToString());

            }

            // Assert
            Assert.False(exceptionWasThrown);
        }
    }
}
