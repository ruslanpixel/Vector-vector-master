using MeisterSoft.Common.Extensions;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public sealed class SdcaRegressionService : IRegressionService
    {
        private const int MaximumNumberOfIterations = 30;

        public float Predict(float[] values, IEnumerable<(float[] values, float result)> samples)
        {
            ValidateArguments(values, samples);

            var inputTrainingData = samples.Select(sample => new InputData
            {
                Features = sample.values,
                Result = sample.result
            }).ToArray();

            var dataForPrediction = new InputData() { Features = values };

            MLContext mlContext = new MLContext();

            int vectorSize = inputTrainingData[0].Features.Length;
            var schemaDef = SchemaDefinition.Create(typeof(InputData));
            schemaDef["Features"].ColumnType = new VectorDataViewType(NumberDataViewType.Single, vectorSize);

            IDataView trainingData = mlContext.Data.LoadFromEnumerable(inputTrainingData, schemaDef);

            var sdcaEstimator = mlContext.Regression.Trainers.Sdca(labelColumnName: nameof(InputData.Result),
                maximumNumberOfIterations: MaximumNumberOfIterations);

            var model = sdcaEstimator.Fit(trainingData);
            var trainedModelParameters = model.Model as LinearRegressionModelParameters;

            var predictionEngine = mlContext.Model.CreatePredictionEngine<InputData, Prediction>(model,
                inputSchemaDefinition: schemaDef);

            var result = predictionEngine.Predict(dataForPrediction);

            return result.Score;
        }

        private static void ValidateArguments(float[] values, IEnumerable<(float[] values, float result)> samples)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            if (samples == null)
                throw new ArgumentNullException(nameof(samples));

            var sampleValuesCounts = samples
                .Select(sample => sample.values.Count())
                .ToArray();

            if (sampleValuesCounts.Any(sampleValuesCount => values.Count() != sampleValuesCount))
                throw new ArgumentException();
        }

        [Obfuscation(Exclude = true)]
        private class InputData
        {
            public float[] Features { get; set; }

            public float Result { get; set; }
            public float Score { get; set; }
        }

        [Obfuscation(Exclude = true)]
        private class Prediction
        {
            [ColumnName("Score")]
            public float Score { get; set; }
        }
    }
}
