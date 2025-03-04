using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class StageMarksRepository : IStageMarksRepository
    {
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IAuthClientFacade _authClientFacade;
        private readonly IUserClientFacade _userClientFacade;
        private readonly InitializerUserAccountSetting initializerUserAccountSetting;

        public StageMarksRepository(
            WithPeriodExpressions withPeriodExpressions,
            IGetQueryableQuery getQueryableQuery,
            IAuthClientFacade authClientFacade,
            IOptions<InitializerUserAccountSetting> options, IUserClientFacade userClientFacade)
        {
            _withPeriodExpressions = withPeriodExpressions;
            _getQueryableQuery = getQueryableQuery;
            _authClientFacade = authClientFacade;
            _userClientFacade = userClientFacade;
            initializerUserAccountSetting = options.Value;
        }

        //todo: проверить коректность выполения запроса
        public async Task<IEnumerable<Guid>> GetTeamleadersByStageMark(Guid stageMarkId)
        {
            var userIdsFromDb = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.StageMark.Id == stageMarkId)
                .SelectMany(smtr => smtr.Team.Users)
                .Select(smtr => smtr.UserId)
                .Distinct()
                .ToArrayAsync();

            //todo: убрать логин когда в auth медод будет анонимным
            var tokens = await _authClientFacade.LoginAsync(new Application.Models.LoginModel
            {
                Username = initializerUserAccountSetting.Username,
                Password = initializerUserAccountSetting.Password
            });
            var teamleadersFromAuth = await _userClientFacade.GetUsersByRoleAsync(tokens.AccessToken,
                VectorRole.Teamleader);

            var teamleaderIdsFromAuth = teamleadersFromAuth
                .Select(u => u.Id)
                .ToArray();

            var teamleaderIds = userIdsFromDb
                .Intersect(teamleaderIdsFromAuth)
                .ToArray();

            return teamleaderIds;
        }

        public async Task<IEnumerable<Guid>> GetStageMarkIdsWithoutTasksByStageMarkPeriod(
            IEnumerable<Guid> stageMarkIds, DateTime from, DateTime to)
        {
            Expression<Func<StageMark, bool>> expression
                = _withPeriodExpressions.GetIntersectionExpression<StageMark>(from, to);

            return await _getQueryableQuery.Execute<StageMark>()
                .Where(stageMark => stageMark.StageTasks.Where(task => !task.IsDeleted).Any() == false)
                .Where(expression)
                .Select(stageMark => stageMark.Id)
                .Where(stageMarkId => stageMarkIds.Contains(stageMarkId))
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetExistentStageMarkIdsByTaskPeriod(IEnumerable<Guid> stageMarkIds,
            DateTime from, DateTime to)
        {
            var nullableStageMarkIds = stageMarkIds
                .Select(id => new Guid?(id))
                .ToArray();

            Expression<Func<StageTask, bool>> expression
                = _withPeriodExpressions.GetIntersectionExpression<StageTask>(from, to);

            var nullableSelectedStageMarkIds = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.StageMarkId != null)
                .Where(expression)
                .Select(task => task.StageMarkId)
                .Distinct()
                .Where(stageMarkId => nullableStageMarkIds.Contains(stageMarkId))
                .ToArrayAsync();

            return nullableSelectedStageMarkIds
                .Select(stageMarkId => stageMarkId.Value)
                .ToArray();
        }

        public async Task<bool> ContainsTeamOnStageMark(Guid teamId, Guid stageMarkId)
        {
            return await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .AnyAsync(smtr => smtr.StageMarkId == stageMarkId && smtr.TeamId == teamId);
        }

        public async Task<Guid[]> GetTeamsByStageMark(Guid stageMarkId)
        {
            return await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.StageMarkId == stageMarkId)
                .Select(smtr => smtr.TeamId)
                .ToArrayAsync();
        }

        public async Task<string> GetStageMarkName(Guid stageMarkId)
        {
            return await _getQueryableQuery.Execute<StageMark>()
             .Where(stageMark => stageMark.Id == stageMarkId)
             .Select(stageMark => stageMark.Mark.Title
                                ?? stageMark.Mark.ParentMark.Title + " " + (stageMark.Mark.Index + 1))
             .FirstOrDefaultAsync();
        }

        public async Task<bool> ContainsTaskWithName(Guid stageMarkId, string name)
        {
            return await _getQueryableQuery.Execute<StageTask>()
              .AnyAsync(task => task.StageMarkId == stageMarkId && task.Name == name);
        }

        public async Task<StageMark[]> GetStageMarksByMark(Guid markId, params string[] includeProperties)
        {
            return await _getQueryableQuery.Execute<StageMark>(includeProperties)
                .Where(stageMark => stageMark.MarkId == markId)
                .ToArrayAsync();
        }

        public async Task<Guid> GetMarkIdByStageMark(Guid stageMarkId)
        {
            return await _getQueryableQuery.Execute<StageMark>()
              .Where(stageMark => stageMark.Id == stageMarkId)
              .Select(stageMark => stageMark.MarkId)
              .FirstOrDefaultAsync();
        }
    }
}
