using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class ExpensesRepository : IExpensesRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public ExpensesRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid> GetProjectByExpense(Guid expenseId)
        {
            return await _getQueryableQuery.Execute<StageExpense>()
                .Where(income => income.Id == expenseId)
                .Select(income => income.Stage.ProjectId)
                .FirstOrDefaultAsync();
        }
    }
}
