using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.StageMarks
{
    public sealed class GetParameterValuesQuery
    {
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetParameterValuesQuery(
            OriginalMarkResolver originalMarkResolver,
            IStageMarksRepository stageMarksRepository,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _originalMarkResolver = originalMarkResolver;
            _stageMarksRepository = stageMarksRepository;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ParameterValuesModel> ExecuteAsync(Guid stageMarkId)
        {
            if (await _existsQuery.ExecuteAsync<StageMark>(stageMarkId) == false)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            var values = await _getQueryableQuery.Execute<StageMarkParameterValue>()
                .Where(smpv => smpv.StageMarkId == stageMarkId)
                .Select(smpv => new ParameterValueModel
                {
                    MarkParameterId = smpv.MarkParameterId,
                    Value = smpv.Value
                })
                .ToArrayAsync();

            var markIdOrPartMarkId = await _stageMarksRepository.GetMarkIdByStageMark(stageMarkId);

            var originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(markIdOrPartMarkId);

            var markParameterIds = await _getQueryableQuery.Execute<MarkParameter>()
                .Where(mp => mp.MarkId == originalMarkId)
                .Select(mp => mp.Id)
                .ToArrayAsync();

            return new ParameterValuesModel
            {
                Values = markParameterIds.Select(markParameterId =>
                {
                    var value = values.FirstOrDefault(v => v.MarkParameterId == markParameterId);

                    return value ?? new ParameterValueModel
                    {
                        MarkParameterId = markParameterId,
                        Value = default
                    };
                }).ToArray()
            };
        }
    }
}
