using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IUserTasksRepository
    {
        Task<int> GetCurrentPlannedMinutes(Guid userId, Guid taskId, DateTime date);
        Task<Dictionary<DateTime, int>> GetTotalPlannedMinutesForAllTasks(Guid userId, DateTime[] dates);
        Task<Dictionary<Guid, (DateTime date, int totalPlannedMinutes)[]>>
            GetTotalPlannedMinutesForAllTasks(Guid[] userIds, DateTime from, DateTime to);
        Task<int> GetCurrentActualMinutes(Guid userId, Guid taskId, DateTime date);
        Task<int> GetTotalActualMinutesForAllTasks(Guid userId, DateTime date);
        Task<int> GetCurrentServiceTaskTime(Guid userId, Guid serviceTaskId, DateTime date);
        Task<Dictionary<DateTime, int>> GetTotalServiceTaskTime(Guid userId, DateTime[] dates);
    }
}
