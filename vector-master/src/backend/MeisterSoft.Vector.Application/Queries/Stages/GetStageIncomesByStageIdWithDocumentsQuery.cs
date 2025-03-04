using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Common.Pagination;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetStageIncomesByStageIdWithDocumentsQuery : IGetStageIncomesByStageIdWithDocumentsQuery
    {
        private readonly IGetQueryableQuery _getQueryable;
        private readonly IPaginationApplicator _pagination;

        public GetStageIncomesByStageIdWithDocumentsQuery(
            IGetQueryableQuery getQueryable,
            IPaginationApplicator pagination)
        {
            _getQueryable = getQueryable;
            _pagination = pagination;
        }

        public async Task<IEnumerable<StageIncome>> ExecuteAsync(Guid stageId)
        {
            var incomes = _getQueryable.Execute<StageIncome>()
                .Include(si => si.DocumentRelations)
                .ThenInclude((DocumentRelation dr) => dr.Document)
                .Where(si => si.StageId == stageId);

            return await _pagination.ApplyAsync(incomes);
        }
    }
}
