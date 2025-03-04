using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public sealed class GetLaborPredictionDataQuery
    {
        private readonly IMarksRepository _marksRepository;
        private readonly IMarkParametersRepository _markParametersRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetLaborPredictionDataQuery(
            IMarksRepository marksRepository,
            IMarkParametersRepository markParametersRepository,
            IGetQueryableQuery getQueryableQuery)
        {
            _marksRepository = marksRepository;
            _markParametersRepository = markParametersRepository;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<LaborPredictionData> GetLaborPredictionData(Guid markId)
        {
            var (formula, isEnabled) = await _marksRepository.GetFormulaByMark(markId);

            (Guid MarkParameterId, string VariableName)[] markParameters =
                (await _markParametersRepository.GetMarkParametersByMark(markId,
                markParameter => new
                {
                    markParameter.Id,
                    markParameter.VariableName
                },
                markParameter => markParameter.IsEnabled))
                .Select(markParameter =>
                (
                    markParameter.Id,
                    VariableName.Normalize(markParameter.VariableName)
                ))
                .ToArray();

            var markParametersWithValuesByStageMarks =
                await GetFilledStageMarkParamterValues(markId, markParameters);

            return new LaborPredictionData
            {
                Formula = Formula.Normalize(formula),
                IsEnabled = isEnabled,
                MarkParameters = markParameters,
                MarkParametersWithValuesByStageMarks = markParametersWithValuesByStageMarks
            };
        }

        private async Task<Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>>
            GetFilledStageMarkParamterValues(Guid markId,
            (Guid MarkParameterId, string VariableName)[] markParameters)
        {
            var stageMarkIds = await _getQueryableQuery.Execute<StageMark>()
                .Where(stageMark => stageMark.MarkId == markId)
                .Where(stageMark => stageMark.Status == StageMarkStatus.Done)
                .Select(stageMark => stageMark.Id)
                .ToArrayAsync();

            var markParameterIds = markParameters
                .Select(markParameter => markParameter.MarkParameterId)
                .ToArray();

            var existentMarkParametersValues = await _getQueryableQuery.Execute<StageMarkParameterValue>()
                .Where(stageMarkParameterValue => stageMarkParameterValue.StageMark.MarkId == markId)
                .Where(stageMarkParameterValue => stageMarkParameterValue.StageMark.Status == StageMarkStatus.Done)
                .Where(stageMarkParameterValue => stageMarkParameterValue.MarkParameter.IsEnabled)
                .Select(stageMarkParameterValue => new
                {
                    stageMarkParameterValue.StageMarkId,
                    stageMarkParameterValue.MarkParameterId,
                    stageMarkParameterValue.Value,
                })
                .ToArrayAsync();

            var markParametersWithValuesByStageMarks
                = new Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>>();

            foreach (var stageMarkId in stageMarkIds)
            {
                var values = new List<(Guid MarkParameterId, int? Value)>();

                foreach (var markParameterId in markParameterIds)
                {
                    int? value = existentMarkParametersValues
                        .FirstOrDefault(v => v.StageMarkId == stageMarkId && v.MarkParameterId == markParameterId)?.Value;
                    values.Add((markParameterId, value));
                }

                markParametersWithValuesByStageMarks.Add(stageMarkId, values);
            }

            return markParametersWithValuesByStageMarks;
        }
    }
}
