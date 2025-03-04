using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface ITeamsRepository
    {
        Task<IEnumerable<Guid>> GetUserIdsByTeamId(Guid teamId);
        Task<IEnumerable<Guid>> GetTeamIdsWithUserId(Guid userId);
        Task<IEnumerable<Guid>> GetMyUserIdsWithMe(Guid userId);
        Task<IEnumerable<Guid>> GetMyAndOldUserIdsWithMe(Guid userId);
        Task<IEnumerable<Guid>> GetTeamIdsWithOldUserId(Guid userId);
        Task<bool> ContainsUserInTeam(Guid userId, Guid teamId);
        Task<Dictionary<Guid, Guid[]>> GetUsersByTeamsContainsUser(Guid userId);
        Task<string> GetTeamName(Guid teamId);
        Task<IEnumerable<Guid>> GetUserIds(Guid teamId);
    }
}
