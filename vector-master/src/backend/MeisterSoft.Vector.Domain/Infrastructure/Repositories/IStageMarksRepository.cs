using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IStageMarksRepository
    {
        Task<IEnumerable<Guid>> GetTeamleadersByStageMark(Guid stageMarkId);
        Task<IEnumerable<Guid>> GetStageMarkIdsWithoutTasksByStageMarkPeriod(IEnumerable<Guid> allowedStageMarkIds,
            DateTime from, DateTime to);
        Task<IEnumerable<Guid>> GetExistentStageMarkIdsByTaskPeriod(IEnumerable<Guid> stageMarkIds,
            DateTime from, DateTime to);
        Task<bool> ContainsTeamOnStageMark(Guid teamId, Guid stageMarkId);
        Task<StageMark[]> GetStageMarksByMark(Guid markId, params string[] includeProperties);
        Task<Guid[]> GetTeamsByStageMark(Guid stageMarkId);
        Task<string> GetStageMarkName(Guid markId);
        Task<bool> ContainsTaskWithName(Guid stageMarkId, string name);
        Task<Guid> GetMarkIdByStageMark(Guid stageMarkId);
    }
}
