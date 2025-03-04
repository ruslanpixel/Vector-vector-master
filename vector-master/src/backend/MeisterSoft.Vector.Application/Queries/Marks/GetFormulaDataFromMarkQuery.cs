using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public sealed class GetFormulaDataFromMarkQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly IGetByIdQuery _getByIdQuery;

        public GetFormulaDataFromMarkQuery(
            IExistsQuery existsQuery,
            OriginalMarkResolver originalMarkResolver,
            IGetByIdQuery getByIdQuery)
        {
            _existsQuery = existsQuery;
            _originalMarkResolver = originalMarkResolver;
            _getByIdQuery = getByIdQuery;
        }

        public async Task<FormulaDataModel> ExecuteAsync(Guid markOrPartMarkId)
        {
            if (await _existsQuery.ExecuteAsync<Mark>(markOrPartMarkId) == false)
                throw new EntityNotFoundException<Mark>(markOrPartMarkId);

            Guid originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(markOrPartMarkId);

            var mark = await _getByIdQuery.ExecuteAsync<Mark>(originalMarkId);

            return new FormulaDataModel
            {
                IsEnabled = mark.IsFormulaEnabled,
                Formula = mark.Formula
            };
        }
    }
}
