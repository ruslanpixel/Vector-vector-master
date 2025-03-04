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
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class MarkTasksRepository : IMarkTasksRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IAuthClientFacade _authClientFacade;
        private readonly IUserClientFacade _userClientFacade;
        private readonly InitializerUserAccountSetting initializerUserAccountSetting;

        public MarkTasksRepository(
            IGetQueryableQuery getQueryableQuery,
            IAuthClientFacade authClientFacade,
            IOptions<InitializerUserAccountSetting> options, IUserClientFacade userClientFacade)
        {
            _getQueryableQuery = getQueryableQuery;
            _authClientFacade = authClientFacade;
            _userClientFacade = userClientFacade;
            initializerUserAccountSetting = options.Value;
        }

        public async Task<Guid[]> GetAllowedUsersForProjectByMarkTask(Guid markTaskId)
        {
            return await _getQueryableQuery.Execute<StageTask>()
                .Where(t => t.Id == markTaskId)
                .SelectMany(t => t.Stage.Project.AllowedUsers)
                .Select(allowedUser=>allowedUser.UserId)
                .ToArrayAsync();
        }

        public async Task<string> GetTaskName(Guid taskId)
        {
            return await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.Id == taskId)
                .Select(task => task.Name)
                .FirstOrDefaultAsync();
        }

        //todo: объединить с StageMarksRepository.GetTeamleadersByStageMark
        public async Task<IEnumerable<Guid>> GetTeamleadersByMarkTask(Guid markTaskId)
        {
            var stageMarkId = await _getQueryableQuery.Execute<StageTask>()
                 .Where(t => t.Id == markTaskId)
                 .Select(t => t.StageMark.Id)
                 .FirstOrDefaultAsync();

            var userIdsFromDb = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.StageMark.Id == stageMarkId)
                .SelectMany(smtr => smtr.Team.Users)
                .Select(ut => ut.UserId)
                .Distinct()
                .ToArrayAsync();

            var tokens = await _authClientFacade.LoginAsync(new Application.Models.LoginModel
            {
                Username = initializerUserAccountSetting.Username,
                Password = initializerUserAccountSetting.Password
            });
            var teamleadersFromAuth = await _userClientFacade.GetUsersByRoleAsync(tokens.AccessToken, VectorRole.Teamleader);

            var teamleaderIdsFromAuth = teamleadersFromAuth
                .Select(u => u.Id)
                .ToArray();

            var teamleaderIds = userIdsFromDb
                .Intersect(teamleaderIdsFromAuth)
                .ToArray();

            return teamleaderIds;
        }

        public async Task<bool> MarkTaskExists(Guid markTaskId)
        {
            return await _getQueryableQuery.Execute<StageTask>()
                .AnyAsync(t => t.Id == markTaskId);
        }
    }
}
