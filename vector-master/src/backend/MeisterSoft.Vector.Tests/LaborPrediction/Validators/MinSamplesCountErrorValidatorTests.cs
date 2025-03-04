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
    public sealed class MinSamplesCountErrorValidatorTests
    {
        private readonly MinSamplesCountErrorValidator validator
            = new MinSamplesCountErrorValidator();

        [Fact]
        public void SamplesCountLessThenNecessary_ErrorWithExpecetedContent()
        {
            // Arrange
            var markParametersWithValuesByStageMarks = new Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>()
            {
                [Guid.NewGuid()] = new List<(Guid MarkParameterId, int? Value)> { (Guid.NewGuid(), 25) }
            };

            // Act
            var error = validator.GetError(markParametersWithValuesByStageMarks);

            // Assert
            Assert.NotNull(error);
            Assert.Equal(ErrorType.TooFewSamples, error.Type);
            Assert.Equal(markParametersWithValuesByStageMarks.Count(), error.ActualCount);
            Assert.Equal(MinSamplesCountErrorValidator.RequiredMinSamplesCount, error.RequiredCount);
        }

        [Fact]
        public void SamplesCountMoreThenNecessary_ErrorIsNull()
        {
            // Arrange
            var markParametersWithValuesByStageMarks = new Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>()
            {
                [Guid.NewGuid()] = new List<(Guid MarkParameterId, int? Value)> { (Guid.NewGuid(), 25) },
                [Guid.NewGuid()] = new List<(Guid MarkParameterId, int? Value)> { (Guid.NewGuid(), 35) },
                [Guid.NewGuid()] = new List<(Guid MarkParameterId, int? Value)> { (Guid.NewGuid(), 45) },
                [Guid.NewGuid()] = new List<(Guid MarkParameterId, int? Value)> { (Guid.NewGuid(), 55) }
            };

            // Act
            var error = validator.GetError(markParametersWithValuesByStageMarks);

            // Assert
            Assert.Null(error);
        }
    }
}
