using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IMarksRepository
    {
        Task<Guid?> GetParentMarkId(Guid partMarkId);
        Task<(string formula, bool isEnabled)> GetFormulaByMark(Guid markId);
    }
}
