using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.Models.Marks.PredictData;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public sealed class GetPredictDataByMarkQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly GetLaborPredictionDataQuery _getLaborPredictionDataQuery;
        private readonly LaborPredictionDataValidator _laborPredictionDataValidator;

        public GetPredictDataByMarkQuery(IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery,
            OriginalMarkResolver originalMarkResolver,
            GetLaborPredictionDataQuery getLaborPredictionDataQuery,
            LaborPredictionDataValidator laborPredictionDataValidator)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
            _originalMarkResolver = originalMarkResolver;
            _getLaborPredictionDataQuery = getLaborPredictionDataQuery;
            _laborPredictionDataValidator = laborPredictionDataValidator;
        }

        public async Task<PredictDataModel> ExecuteAsync(Guid markOrPartMarkId)
        {
            if (await _existsQuery.ExecuteAsync<Mark>(markOrPartMarkId) == false)
                throw new EntityNotFoundException<Mark>(markOrPartMarkId);

            Guid originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(markOrPartMarkId);

            var data = await _getLaborPredictionDataQuery.GetLaborPredictionData(originalMarkId);

            if (_laborPredictionDataValidator.GetErrors(data).Any())
                throw new BadRequestException("Data is invalid!");

            var samples = await _getQueryableQuery.Execute<StageMark>()
                .Where(stageMark => stageMark.MarkId == markOrPartMarkId)
                .Select(stageMark => new SampleModel
                {
                    ProjectId = stageMark.Stage.Project.Id,
                    ProjectName = stageMark.Stage.Project.Name,
                    StageId = stageMark.Stage.Id,
                    StageName = stageMark.Stage.Name,
                    StageMarkId = stageMark.Id
                })
                .ToArrayAsync();

            var stageMarksWithTime = await _getQueryableQuery.Execute<UserTaskRelation>()
                .Where(utr => utr.UserTask.Task.StageMark.MarkId == markOrPartMarkId)
                .Select(utr => new
                {
                    utr.UserTask.Task.StageMarkId,
                    utr.ActualMinutes
                })
                .GroupBy(a => a.StageMarkId)
                .Select(group => new
                {
                    StageMarkId = group.Key.GetValueOrDefault(),
                    TotalActualMinutes = group.Sum(groupItem => groupItem.ActualMinutes)
                }).ToListAsync();

            foreach (var sample in samples)
            {
                var stageMark = stageMarksWithTime.FirstOrDefault(
                    stageMarkWithTime => stageMarkWithTime.StageMarkId == sample.StageMarkId);

                if (stageMark != null)
                    sample.TotalActualMinutes = stageMark.TotalActualMinutes;
            }

            return new PredictDataModel
            {
                Samples = samples
            };
        }
    }
}
