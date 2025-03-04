using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IProjectsRepository
    {
        Task<Guid[]> GetAllowedUsersByProject(Guid projectId);
        Task<IEnumerable<T>> GetAllProjects<T>(Expression<Func<Project, T>> projectSepector,
            Expression<Func<Project, bool>> projectCondition = null);
        Task<IEnumerable<T>> GetProjectsByAllowedUser<T>(Expression<Func<Project, T>> projectSepector,
            Guid projectManagerId, Expression<Func<Project, bool>> projectCondition = null);
        Task<IEnumerable<T>> GetProjectsHavingAnyTeam<T>(Expression<Func<Project, T>> projectSepector,
            IEnumerable<Guid> teamIds, Expression<Func<Project, bool>> projectCondition = null);
        Task<IEnumerable<Guid>> GetProjectsContainedTeam(Guid userId);
        Task<IEnumerable<T>> GetTeamsByProject<T>(Guid projectId, Expression<Func<StageMarkTeamRelation, T>> smtrSepector);
        Task<string> GetProjectName(Guid projectId);
        Task<bool> UserContainsInAllowedUsers(Guid projectId, Guid userId);
    }
}
