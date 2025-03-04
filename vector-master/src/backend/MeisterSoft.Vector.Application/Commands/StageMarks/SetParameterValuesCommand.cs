using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public sealed class SetParameterValuesCommand
    {
        private readonly ParameterValuesValidator _parameterValuesValidator;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly StageMarksService _stageMarksService;
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly IUpdateCommand _updateCommand;

        public SetParameterValuesCommand(
            ParameterValuesValidator parameterValuesValidator,
            IGetByIdQuery getByIdQuery,
            StageMarksService stageMarksService,
            OriginalMarkResolver originalMarkResolver,
            IUpdateCommand updateCommand)
        {
            _parameterValuesValidator = parameterValuesValidator;
            _getByIdQuery = getByIdQuery;
            _stageMarksService = stageMarksService;
            _originalMarkResolver = originalMarkResolver;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid stageMarkId, ParameterValuesModel parameterValuesModel)
        {
            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId, ignoreQueryFilters: false,
                $"{nameof(StageMark.ParameterValues)}");

            if (stageMark == null || stageMark.IsDeleted)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            var markParameterValueTuples = parameterValuesModel.Values
                .Select(parameterValueModel => (parameterValueModel.MarkParameterId, parameterValueModel.Value))
                .ToArray();

            var markParameterIds = markParameterValueTuples
                .Select(tuple => tuple.MarkParameterId)
                .ToArray();

            var originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(stageMark.MarkId);

            _parameterValuesValidator.ValidateAllParametersUnique(markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersExists(markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersBelongToTheMark(originalMarkId, markParameterIds);
            await _parameterValuesValidator.ValidateAllParametersContains(originalMarkId, markParameterIds);

            await _stageMarksService.SetValues(stageMark, markParameterValueTuples, originalMarkId);

            await _updateCommand.ExecuteAsync(stageMark);
        }
    }
}
