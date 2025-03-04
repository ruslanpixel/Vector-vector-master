using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IMarkTasksRepository
    {
        Task<IEnumerable<Guid>> GetTeamleadersByMarkTask(Guid markTaskId);
        Task<Guid[]> GetAllowedUsersForProjectByMarkTask(Guid markTaskId);
        Task<bool> MarkTaskExists(Guid markTaskId);
        Task<string> GetTaskName(Guid taskId);
    }
}
