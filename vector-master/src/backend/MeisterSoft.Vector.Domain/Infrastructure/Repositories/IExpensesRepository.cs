using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IExpensesRepository
    {
        Task<Guid> GetProjectByExpense(Guid expenseId);
    }
}
