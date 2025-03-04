using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.LaborPrediction;
using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents;
using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;
using MeisterSoft.Vector.Application.LaborPrediction.Models.StageMarkErrorTree;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents
    .WrongFormulaErrorContentModel;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public sealed class GetCheckMarkModelQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly GetLaborPredictionDataQuery _getLaborPredictionDataQuery;
        private readonly LaborPredictionDataValidator _laborPredictionDataValidator;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetCheckMarkModelQuery(
            IExistsQuery existsQuery,
            GetLaborPredictionDataQuery getLaborPredictionDataQuery,
            LaborPredictionDataValidator laborPredictionDataValidator,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _getLaborPredictionDataQuery = getLaborPredictionDataQuery;
            _laborPredictionDataValidator = laborPredictionDataValidator;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<CheckModel> ExecuteAsync(Guid markId)
        {
            if (await _existsQuery.ExecuteAsync<Mark>(markId) == false)
                throw new EntityNotFoundException<Mark>(markId);

            var laborPredictionData = await _getLaborPredictionDataQuery.GetLaborPredictionData(markId);

            var errors = _laborPredictionDataValidator.GetErrors(laborPredictionData);

            var errorModels = errors
                .Where(error => error.Type.IsParameterErrorType())
                .Select(error => new CheckErrorModel
                {
                    Type = error.Type.ToViewErrorType(),
                    Content = error.ToContent()
                }).ToList();

            var wrongFormulaErrorModel = errors
                .Where(error => error.Type.IsFormulaErrorType())
                .Select(error => new WrongFormulaErrorModel
                {
                    Type = error.Type.ToViewFormulaErrorType(),
                    Content = error.ToFormulaContent()

                }).ToArray();


            await SetWithEmptyParametersErrorTree(errorModels);
            await SetCalculateFormulaErrorTree(wrongFormulaErrorModel);

            if (wrongFormulaErrorModel.Any())
            {
                errorModels.Add(new CheckErrorModel
                {
                    Type = ViewErrorType.WrongFormula,
                    Content = new WrongFormulaErrorContentModel
                    {
                        Errors = wrongFormulaErrorModel
                    }
                });
            }

            return new CheckModel
            {
                Success = errors.NotAny(),
                Errors = errorModels.ToArray()
            };
        }

        private async Task SetWithEmptyParametersErrorTree(List<CheckErrorModel> errorModels)
        {
            var SamplesWithEmptyParametersErrorModel = errorModels
              .FirstOrDefault(model => model.Type == ViewErrorType.SamplesWithEmptyParameters);

            if (SamplesWithEmptyParametersErrorModel != null)
            {
                var cannotCalculateErrorContent =
                    SamplesWithEmptyParametersErrorModel.Content as SamplesWithEmptyParametersErrorContentModel;

                var stageMarkIds = cannotCalculateErrorContent.StageMarks
                    .Select(stageMark => stageMark.StageMarkId)
                    .ToArray();

                cannotCalculateErrorContent.Tree = await GetStageMarksErrorTree(stageMarkIds);
            }
        }

        private async Task SetCalculateFormulaErrorTree(WrongFormulaErrorModel[] wrongFormulaErrorModel)
        {
            var cannotCalculateErrorModel = wrongFormulaErrorModel
                .FirstOrDefault(model => model.Type == ViewFormulaErrorType.CannotCalculate);

            if (cannotCalculateErrorModel != null)
            {
                var cannotCalculateErrorContent =
                    cannotCalculateErrorModel.Content as CannotCalculateFormulaErrorContentModel;

                var stageMarkIds = cannotCalculateErrorContent.StageMarks
                    .Select(stageMark => stageMark.StageMarkId)
                    .ToArray();

                cannotCalculateErrorContent.Tree = await GetStageMarksErrorTree(stageMarkIds);
            }
        }

        private async Task<ProjectModel[]> GetStageMarksErrorTree(Guid[] stageMarkIds)
        {
            var stageMarkItems = await _getQueryableQuery.Execute<StageMark>()
                .Where(stageMark => stageMarkIds.Contains(stageMark.Id))
                .Select(stageMark => new
                {
                    StageMarkId = stageMark.Id,
                    StageMarkName = stageMark.Mark.Title
                            ?? stageMark.Mark.ParentMark.Title + " " + (stageMark.Mark.Index + 1),
                    StageId = stageMark.Stage.Id,
                    StageName = stageMark.Stage.Name,
                    ProjectId = stageMark.Stage.Project.Id,
                    ProjectName = stageMark.Stage.Project.Name,
                })
                .ToArrayAsync();

            return stageMarkItems
                .GroupBy(item => new
                {
                    item.ProjectId,
                    item.ProjectName
                })
                .Select(groupByProject => new ProjectModel
                {
                    ProjectId = groupByProject.Key.ProjectId,
                    ProjectName = groupByProject.Key.ProjectName,
                    Stages = groupByProject
                        .GroupBy(groupByProjectItem => new
                        {
                            groupByProjectItem.StageId,
                            groupByProjectItem.StageName,
                        })
                        .Select(groupByStage => new StageModel
                        {
                            StageId = groupByStage.Key.StageId,
                            StageName = groupByStage.Key.StageName,
                            StageMarks = groupByStage
                                .Select(groupByStageItem => new StageMarkModel
                                {
                                    StageMarkId = groupByStageItem.StageMarkId,
                                    StageMarkName = groupByStageItem.StageMarkName
                                })
                                .ToArray()
                        })
                        .ToArray()
                })
                .ToArray();
        }
    }
}
