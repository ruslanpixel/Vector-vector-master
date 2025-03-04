using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Commands.StageMarks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.LaborPrediction;
using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.StageMarks
{
    public sealed class GetPredictLaborForStageMarkQuery
    {
        private readonly StageMarksService _stageMarksService;
        private readonly ParameterValuesValidator _parameterValuesValidator;
        private readonly IExistsQuery _existsQuery;
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly GetLaborPredictionDataQuery _getLaborPredictionDataQuery;
        private readonly LaborPredictionDataValidator _laborPredictionDataValidator;
        private readonly LaborPredictionService _laborPredictionService;

        public GetPredictLaborForStageMarkQuery(
            StageMarksService stageMarksService,
            ParameterValuesValidator parameterValuesValidator,
            IExistsQuery existsQuery,
            IStageMarksRepository stageMarksRepository,
            GetLaborPredictionDataQuery getLaborPredictionDataQuery,
            LaborPredictionDataValidator laborPredictionDataValidator,
            LaborPredictionService laborPredictionService)
        {
            _stageMarksService = stageMarksService;
            _parameterValuesValidator = parameterValuesValidator;
            _existsQuery = existsQuery;
            _stageMarksRepository = stageMarksRepository;
            _getLaborPredictionDataQuery = getLaborPredictionDataQuery;
            _laborPredictionDataValidator = laborPredictionDataValidator;
            _laborPredictionService = laborPredictionService;
        }

        public async Task<PredictedLaborWithCheckModel> ExecuteAsync(GetLaborPredictModel getLaborPredictModel)
        {
            var stageMarkId = getLaborPredictModel.StageMarkId;
            var markId = getLaborPredictModel.MarkId;

            if (await _existsQuery.ExecuteAsync<Mark>(markId) == false)
                throw new EntityNotFoundException<Mark>(markId);

            if (stageMarkId.HasValue)
            {
                if (await _existsQuery.ExecuteAsync<StageMark>(stageMarkId.Value) == false)
                    throw new EntityNotFoundException<StageMark>(stageMarkId.Value);

                var actualMarkId = await _stageMarksRepository.GetMarkIdByStageMark(stageMarkId.Value);
                if (actualMarkId != markId)
                    throw new BadRequestException("Mark not belong to StageMark");
            }

            var markParameterIds = getLaborPredictModel.Values
                .Select(parameterValue => parameterValue.MarkParameterId)
                .ToArray();

            _parameterValuesValidator.ValidateAllParametersUnique(markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersExists(markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersBelongToTheMark(getLaborPredictModel.MarkId,
                markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersContains(getLaborPredictModel.MarkId,
                markParameterIds);

            var values = getLaborPredictModel.Values
                .Select(pv => (pv.MarkParameterId, pv.Value))
                .ToArray();

            await _stageMarksService.ValidateValues(markId, values);

            var laborPredictionData = await _getLaborPredictionDataQuery.GetLaborPredictionData(markId);

            var errors = _laborPredictionDataValidator.GetErrors(laborPredictionData);

            int? predictedLabor = null;

            if (errors.NotAny())
            {
                predictedLabor = await _laborPredictionService.PredictLabor(markId, stageMarkId,
                    laborPredictionData, getLaborPredictModel.Values);
            }

            var errorTypes = errors.Select(error =>
            {
                if (error.Type.IsFormulaErrorType())
                    return ViewErrorType.WrongFormula;

                return error.Type.ToViewErrorType();

            }).ToArray();

            return new PredictedLaborWithCheckModel()
            {
                PredictedLabor = predictedLabor,
                ErrorTypes = errorTypes
            };
        }
    }
}
