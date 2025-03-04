using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IIncomesRepository
    {
        Task<Guid> GetProjectByIncome(Guid incomeId);
    }
}
