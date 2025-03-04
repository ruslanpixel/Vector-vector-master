using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Authentication;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using MeisterSoft.Vector.Infrastructure.Facades.Auth;
using MeisterSoft.Vector.Shared;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class ChangeAllRolesTypeToSystemMigrator
    {
        private readonly IAuthenticationClient _authenticationClient;
        private readonly IRolesClient _rolesClient;
        private readonly ISettingsService _settingsService;
        private readonly InitializerUserAccountSetting _initializerUserAccountSetting;

        public ChangeAllRolesTypeToSystemMigrator(
            IOptions<InitializerUserAccountSetting> initializerUserAccountSettingOptions,
            IAuthenticationClient authenticationClient,
            IRolesClient rolesClient,
            ISettingsService settingsService)
        {
            _authenticationClient = authenticationClient;
            _rolesClient = rolesClient;
            _settingsService = settingsService;
            _initializerUserAccountSetting = initializerUserAccountSettingOptions.Value;
        }

        public async Task MigrateAsync()
        {
            Log.Warning($"Migration of set teamIds to UserTasks started");

            if (await AlreadyMigrated())
            {
                Log.Warning($"Migration already done");

                return;
            }

            var accessToken = (await _authenticationClient.Login(new AuthenticationClientInfo
            {
                Username = _initializerUserAccountSetting.Username,
                Password = _initializerUserAccountSetting.Password,
                ProviderId = null
            })).AccessToken;

            _rolesClient.SetJwtToken(accessToken);

            var allExistsRoles = await _rolesClient.GetAll();

            var roleIds = allExistsRoles.Select(role => role.Id).ToArray();

            await _rolesClient.ChangeRolesType(new ChangeRolesTypeClientInfo
            {
                RoleIds = roleIds,
                IsSystem = true
            });

            await SetAlreadyMigratedFlag();

            Log.Warning($"All System roles migration completed.");
        }

        private async Task<bool> AlreadyMigrated()
        {
            string value = await _settingsService.GetSetting(
                EnvironmentParameterName.AllSystemRolesMigrationCompleted);

            if (value == null)
                return false;

            if (bool.TryParse(value, out bool result))
                return result;

            return false;
        }

        private async Task SetAlreadyMigratedFlag()
        {
            await _settingsService.SetSetting(EnvironmentParameterName.AllSystemRolesMigrationCompleted,
                true.ToString());
        }
    }
}
