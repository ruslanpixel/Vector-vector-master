using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Common.Pagination;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetStageExpensesByStageIdWithDocumentsQuery : IGetStageExpensesByStageIdWithDocumentsQuery
    {
        private readonly IGetQueryableQuery _getQueryableStageExpense;
        private readonly IPaginationApplicator _pagination;

        public GetStageExpensesByStageIdWithDocumentsQuery(
            IGetQueryableQuery getQueryableStageExpense,
            IPaginationApplicator pagination)
        {
            _getQueryableStageExpense = getQueryableStageExpense;
            _pagination = pagination;
        }

        public async Task<IEnumerable<StageExpense>> ExecuteAsync(Guid stageId)
        {
            var expenses = _getQueryableStageExpense.Execute<StageExpense>()
                .Include(si => si.Counterparty)
                .Include(si => si.DocumentRelations)
                .ThenInclude((DocumentRelation dr) => dr.Document)
                .Where(si => si.StageId == stageId);

            return await _pagination.ApplyAsync(expenses);
        }
    }
}
