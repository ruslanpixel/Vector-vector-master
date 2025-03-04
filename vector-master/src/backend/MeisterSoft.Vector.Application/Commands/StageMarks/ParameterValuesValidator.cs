using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public sealed class ParameterValuesValidator
    {
        public static readonly string MarkParameterIdsHasDublicates
            = $"MarkParameterIds has dublicates";
        public static readonly string OneOrMoreMarkParametersWereNotFound
            = $"One or more {nameof(MarkParameter)}(s) were not found.";
        public static readonly string OneOrMoreMarkParametersBelongToTheAnotherMark
            = $"One or more {nameof(MarkParameter)}(s) belong to the another Mark.";
        public static readonly string NotAllMarkParametersOfMarkAreSet
            = $"Not all {nameof(MarkParameter)}(s) of Mark are set.";
        private readonly IGetQueryableQuery _getQueryableQuery;

        public ParameterValuesValidator(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public void ValidateAllParametersUnique(Guid[] markParameterIds)
        {
            if (markParameterIds.Distinct().Count() != markParameterIds.Count())
                throw new BadRequestException(MarkParameterIdsHasDublicates);
        }

        public async Task ValidateAllParametersExists(Guid[] markParameterIds)
        {
            int existingMarkParametersCount = await _getQueryableQuery.Execute<MarkParameter>()
                .Where(markParameter => markParameterIds.Contains(markParameter.Id))
                .CountAsync();

            if (existingMarkParametersCount != markParameterIds.Count())
                throw new BadRequestException(OneOrMoreMarkParametersWereNotFound);
        }

        public async Task ValidateAllParametersBelongToTheMark(Guid markId, Guid[] markParameterIds)
        {
            int existingMarkParametersCount = await _getQueryableQuery.Execute<MarkParameter>()
                .Where(markParameter => markParameterIds.Contains(markParameter.Id))
                .Where(markParameter => markParameter.MarkId == markId)
                .CountAsync();

            if (existingMarkParametersCount != markParameterIds.Count())
                throw new BadRequestException(OneOrMoreMarkParametersBelongToTheAnotherMark);
        }

        public async Task ValidateAllParametersContains(Guid markId, Guid[] markParameterIds)
        {
            int markParametersCount = await _getQueryableQuery.Execute<MarkParameter>()
              .Where(markParameter => markParameter.MarkId == markId)
              .CountAsync();

            if (markParametersCount != markParameterIds.Count())
                throw new BadRequestException(NotAllMarkParametersOfMarkAreSet);
        }
    }
}
