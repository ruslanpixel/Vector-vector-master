using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetStageIncomeByIdWithDocumentsQuery : IGetStageIncomeByIdWithDocumentsQuery
    {
        private readonly IGetQueryableQuery _getQueryable;

        public GetStageIncomeByIdWithDocumentsQuery(IGetQueryableQuery getQueryable)
        {
            _getQueryable = getQueryable;
        }

        //todo: оптимизировать
        public async Task<StageIncome> ExecuteAsync(Guid incomeId)
        {
            return await _getQueryable.Execute<StageIncome>()
                .Include(si => si.DocumentRelations)
                .ThenInclude((DocumentRelation dr) => dr.Document)
                .FirstOrDefaultAsync(i => i.Id == incomeId);
        }
    }
}
