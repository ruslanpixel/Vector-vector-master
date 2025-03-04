using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetStageExpenseByIdWithDocumentsQuery : IGetStageExpenseByIdWithDocumentsQuery
    {
        private readonly IGetQueryableQuery _getQueryable;

        public GetStageExpenseByIdWithDocumentsQuery(IGetQueryableQuery getQueryable)
        {
            _getQueryable = getQueryable;
        }

        public async Task<StageExpense> ExecuteAsync(Guid expenseId)
        {
            return await _getQueryable.Execute<StageExpense>()
                .Include(si => si.Counterparty)
                .Include(si => si.DocumentRelations)
                .ThenInclude((DocumentRelation dr) => dr.Document)
                .FirstOrDefaultAsync(i => i.Id == expenseId);
        }
    }
}
