using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public class CreateManyStageMarksOnStageCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly ParameterValuesValidator _parameterValuesValidator;
        private readonly IExistsQuery _existsQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly StageMarksService _stageMarksService;
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly IUpdateCommand _updateCommand;

        public CreateManyStageMarksOnStageCommand(
            AccessToProjectChecker accessToProjectChecker,
            ParameterValuesValidator parameterValuesValidator,
            IExistsQuery existsQuery,
            ICurrentUserStorage currentUserStorage,
            IGetByIdQuery getByIdQuery,
            IGetQueryableQuery getQueryableQuery,
            StageMarksService stageMarksService,
            OriginalMarkResolver originalMarkResolver,
            IUpdateCommand updateCommand)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _parameterValuesValidator = parameterValuesValidator;
            _existsQuery = existsQuery;
            _currentUserStorage = currentUserStorage;
            _getByIdQuery = getByIdQuery;
            _getQueryableQuery = getQueryableQuery;
            _stageMarksService = stageMarksService;
            _originalMarkResolver = originalMarkResolver;
            _updateCommand = updateCommand;
        }

        public async Task<StageMarkModel[]> ExecuteAsync(Guid stageId,
            CreateMarkOnStageModel[] createMarksOnStageModels)
        {
            var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId,
                $"{nameof(Stage.StageMarks)}");

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            var allDocumentIds = createMarksOnStageModels.SelectMany(m => m.DocumentIds).ToArray();
            if (allDocumentIds.Count() != 0 && await _existsQuery.ExecuteAsync<Document>(allDocumentIds) == false)
                throw new NotFoundException("documentIds contains nonexistent id(s)");

            var markIds = createMarksOnStageModels.Select(model => model.MarkId.Value).ToArray();
            Mark[] marks = await _getQueryableQuery.Execute<Mark>(
                $"{nameof(Mark.MarkTeamRelations)}",
                $"{nameof(Mark.ParentMark)}.{nameof(Mark.MarkTeamRelations)}")
                .Where(s => markIds.Contains(s.Id))
                .ToArrayAsync();
            marks.ValidateAllIdsExists(markIds);

            ICreateStageMarkDto[] dtos = createMarksOnStageModels;

            foreach (var dto in dtos)
            {
                dto.Mark = marks.First(m => m.Id == dto.MarkId);

                var markParameterIds = dto.ParameterValues
                    .Select(parameterValue => parameterValue.markParameterId)
                    .ToArray();

                var originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(dto.Mark.Id);

                _parameterValuesValidator.ValidateAllParametersUnique(markParameterIds);
                await _parameterValuesValidator.ValidateAllParametersExists(markParameterIds);
                await _parameterValuesValidator.ValidateAllParametersBelongToTheMark(originalMarkId, markParameterIds);
                await _parameterValuesValidator.ValidateAllParametersContains(originalMarkId, markParameterIds);

                await _stageMarksService.ValidateValues(originalMarkId, dto.ParameterValues);
            }

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            StageMark[] stageMarks = AddMarks(stage, dtos, currentUserId);

            await _updateCommand.ExecuteAsync(stage);

            return stageMarks
                .Select(sm => new StageMarkModel(sm))
                .ToArray();
        }

        public StageMark[] AddMarks(Stage stage, IEnumerable<ICreateStageMarkDto> dtos, Guid currentUserId)
        {
            var result = new List<StageMark>();

            foreach (var dto in dtos)
            {
                var stageMark = stage.AddMark(dto, currentUserId);

                result.Add(stageMark);
            }

            return result.ToArray();
        }
    }
}
