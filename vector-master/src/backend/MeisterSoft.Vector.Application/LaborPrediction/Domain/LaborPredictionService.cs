using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public sealed class LaborPredictionService
    {
        private readonly IFormulaCalculator _formulaCalculator;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly PredictCacheService _predictCacheService;
        private readonly IRegressionService _regressionService;

        public LaborPredictionService(
            IFormulaCalculator formulaCalculator,
            IGetQueryableQuery getQueryableQuery,
            PredictCacheService predictCacheService,
            IRegressionService regressionService)
        {
            _formulaCalculator = formulaCalculator;
            _getQueryableQuery = getQueryableQuery;
            _predictCacheService = predictCacheService;
            _regressionService = regressionService;
        }

        public async Task<int> PredictLabor(Guid markId, Guid? stageMarkId, LaborPredictionData data,
            IReadOnlyCollection<ParameterValueModel> parameterValues)
        {
            float[] values = GetValues(parameterValues, data);

            var samples = await GetSameples(markId, stageMarkId, data);

            if (_predictCacheService.TryGet(values, samples, out float result))
                return ConvertResult(result);

            var predictedResult = _regressionService.Predict(values, samples);

            _predictCacheService.Add(values, samples, predictedResult);

            return ConvertResult(predictedResult);
        }

        private static int ConvertResult(float result)
        {
            if (result < 0)
                return 0;

            const int MinutesInHour = 60;
            return Convert.ToInt32(Math.Round(result / MinutesInHour));
        }

        private async Task<List<(float[] values, float result)>> GetSameples(Guid markId, Guid? stageMarkId,
            LaborPredictionData data)
        {
            List<(float[] values, float result)> samples = new List<(float[] values, float result)>();

            var totalActualMinutesByStageMarks =
                await GetTotalActualMinutesForStageMarksByMark(markId);

            Dictionary<Guid, Dictionary<string, int>> variablesWithValuesByStageMarks =
                data.MarkParametersWithValuesByStageMarks
                    .Where(kvp => stageMarkId.HasValue ? kvp.Key != stageMarkId : true)
                    .OrderBy(kvp => kvp.Key)
                    .Select(kvp => new
                    {
                        StageMarkId = kvp.Key,
                        Variables = kvp.Value.Select(tuple =>
                        {
                            return (data.MarkParameters.First(mp => mp.MarkParameterId
                                == tuple.MarkParameterId).VariableName, tuple.Value.Value);
                        }).ToArray()
                    }).ToDictionary(a => a.StageMarkId, a => a.Variables.ToDictionary(
                        b => b.VariableName,
                        b => b.Value));

            if (data.IsEnabled)
            {
                foreach (var variablesWithValuesByStageMark in variablesWithValuesByStageMarks)
                {
                    var value = _formulaCalculator.Calculate(data.Formula, variablesWithValuesByStageMark.Value);
                    totalActualMinutesByStageMarks.TryGetValue(variablesWithValuesByStageMark.Key,
                        out int result);

                    samples.Add((new float[] { (float)value }, result));
                }
            }
            else
            {
                foreach (var variablesWithValuesByStageMark in variablesWithValuesByStageMarks)
                {
                    var currentValues = variablesWithValuesByStageMark.Value
                        .OrderBy(a => a.Key)
                        .Select(a => (float)a.Value)
                        .ToArray();

                    totalActualMinutesByStageMarks.TryGetValue(variablesWithValuesByStageMark.Key,
                        out int currentResult);

                    samples.Add((currentValues, currentResult));
                }
            }

            return samples;
        }

        private float[] GetValues(IReadOnlyCollection<ParameterValueModel> parameterValues,
            LaborPredictionData data)
        {
            if (data.IsEnabled)
            {
                Dictionary<string, int> variableValuesByNames = data.MarkParameters
                    .Select(tuple =>
                    {
                        var t = parameterValues.First(pv => pv.MarkParameterId == tuple.MarkParameterId);

                        return (tuple.VariableName, t.Value);
                    })
                    .ToDictionary(a => a.VariableName, a => a.Value.Value);

                var value = _formulaCalculator.Calculate(data.Formula, variableValuesByNames);

                return new float[] { (float)value };
            }
            else
            {
                return parameterValues
                   .OrderBy(parameterValue => parameterValue.MarkParameterId)
                   .Where(parameterValue => parameterValue.Value != null)
                   .Select(parameterValue => (float)parameterValue.Value.Value)
                   .ToArray();
            }
        }

        private async Task<Dictionary<Guid, int>> GetTotalActualMinutesForStageMarksByMark(Guid markId)
        {
            var totalPlannedMinutesByStageMarks = await _getQueryableQuery.Execute<UserTaskRelation>()
                .Where(utr => utr.UserTask.Task.StageMark.MarkId == markId)
                .Select(utr => new
                {
                    utr.UserTask.Task.StageMarkId,
                    utr.ActualMinutes
                })
                .GroupBy(a => a.StageMarkId)
                .Select(group => new
                {
                    StageMarkId = group.Key,
                    TotalActualMinutes = group.Sum(a => a.ActualMinutes)
                })
                .ToArrayAsync();

            return totalPlannedMinutesByStageMarks.ToDictionary(
                a => a.StageMarkId.Value,
                a => a.TotalActualMinutes);
        }
    }
}
