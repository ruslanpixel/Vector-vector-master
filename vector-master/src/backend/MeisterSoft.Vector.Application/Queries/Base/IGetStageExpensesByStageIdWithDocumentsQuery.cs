using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetStageExpensesByStageIdWithDocumentsQuery
    {
        Task<IEnumerable<StageExpense>> ExecuteAsync(Guid expenseId);
    }
}
