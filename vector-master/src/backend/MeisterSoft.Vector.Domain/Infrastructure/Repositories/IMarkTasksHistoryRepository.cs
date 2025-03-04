using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IMarkTasksHistoryRepository
    {
        Task AddMarkTaskHistoryItem(TaskHistoryItem taskHistoryItem);
    }
}
