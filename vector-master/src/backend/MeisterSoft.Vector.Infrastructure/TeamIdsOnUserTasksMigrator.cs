using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Commands.UserTasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class TeamIdsOnUserTasksMigrator
    {
        private readonly DefaultContext _defaultContext;
        private readonly UserTaskTeamResolver _userTaskTeamResolver;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ISettingsService _settingsService;

        public TeamIdsOnUserTasksMigrator(
            DefaultContext defaultContext,
            UserTaskTeamResolver userTaskTeamResolver,
            IGetQueryableQuery getQueryableQuery,
            ISettingsService settingsService)
        {
            _defaultContext = defaultContext;
            _userTaskTeamResolver = userTaskTeamResolver;
            _getQueryableQuery = getQueryableQuery;
            _settingsService = settingsService;
        }

        public async Task MigrateAsync()
        {
            Log.Warning($"Migration of set teamIds to UserTasks started");

            if (await AlreadyMigrated())
            {
                Log.Warning($"Migration already done");

                return;
            }

            var userTasks = await _getQueryableQuery.Execute<UserTask>()
                .Where(ut => ut.Task.StageMarkId != null)
                .Where(ut => ut.TeamId == null)
                .ToArrayAsync();

            Log.Warning($"UserTasks count to migrate: {userTasks.Length}");

            int successfully = 0;
            int falied = 0;

            foreach (var userTask in userTasks)
            {
                Guid? teamId = null;
                try
                {
                    teamId = await _userTaskTeamResolver.ResolveTeamId(taskId: userTask.TaskId, userId: userTask.UserId);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error while resolve teamId");
                }

                if (teamId == null)
                    falied++;
                else
                    successfully++;

                userTask.TeamId = teamId;
            }

            await _defaultContext.SaveChangesAsync();

            Log.Warning($"UserTasks count migrated successfully: {successfully}");
            Log.Warning($"UserTasks count migrated falied: {falied}");

            Log.Warning($"Migration of set teamIds to UserTasks finished");

            await SetDocumentsAlreadyMigratedFlag();

            Log.Warning($"Flag of set teamIds to UserTasks done set");
        }

        private async Task<bool> AlreadyMigrated()
        {
            string value = await _settingsService.GetSetting(EnvironmentParameterName.SetTeamIdsOnUserTasks);

            if (value == null)
                return false;

            if (bool.TryParse(value, out bool result))
                return result;

            return false;
        }

        private async Task SetDocumentsAlreadyMigratedFlag()
        {
            await _settingsService.SetSetting(EnvironmentParameterName.SetTeamIdsOnUserTasks, true.ToString());
        }
    }
}
