using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class MarkTasksHistoryRepository : IMarkTasksHistoryRepository
    {
        private readonly ICreateCommand _createCommand;

        public MarkTasksHistoryRepository(ICreateCommand createCommand)
        {
            _createCommand = createCommand;
        }

        public async Task AddMarkTaskHistoryItem(TaskHistoryItem taskHistoryItem)
        {
            await _createCommand.ExecuteAsync(taskHistoryItem);
        }
    }
}
