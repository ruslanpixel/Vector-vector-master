using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.Tests.LaborPrediction.Validators
{
    public sealed class SamplesWithEmptyParametersValidatorTests
    {
        private readonly SamplesWithEmptyParametersValidator validator = new SamplesWithEmptyParametersValidator();

        [Fact]
        public void SamplesHasSingleSampleWithEmptyAndSetValue_ErrorWithExpecetedContent()
        {
            // Arrange
            var stageMarkId = Guid.NewGuid();
            var parametersWithoutValueCount = 1;
            var markParametersWithValuesByStageMarks = new Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>()
            {
                [stageMarkId] = new List<(Guid MarkParameterId, int? Value)>()
                {
                    (Guid.NewGuid(), null),
                    (Guid.NewGuid(), 25)
                }
            };

            // Act
            var error = validator.GetError(markParametersWithValuesByStageMarks);

            // Assert
            Assert.NotNull(error);
            Assert.Equal(ErrorType.SamplesWithEmptyParameters, error.Type);

            Assert.Single(error.StageMarks);
            Assert.Equal(stageMarkId, error.StageMarks.First().StageMarkId);
            Assert.Equal(parametersWithoutValueCount, error.StageMarks.First().NotSetValuesCount);
        }

        [Fact]
        public void AllSamplesWithSetParameters_ErrorIsNull()
        {
            // Arrange
            var stageMarkId = Guid.NewGuid();
            var markParametersWithValuesByStageMarks = new Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>
            {
                [stageMarkId] = new List<(Guid MarkParameterId, int? Value)>
                {
                    (Guid.NewGuid(), 15),
                    (Guid.NewGuid(), 25)
                }
            };

            // Act
            var error = validator.GetError(markParametersWithValuesByStageMarks);

            // Assert
            Assert.Null(error);
        }

    }
}
