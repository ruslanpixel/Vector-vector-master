using MeisterSoft.Common;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public class DefaultPagesByRolesService
    {
        private const string DefaultPagesByRolesKey = "DefaultPagesByRoles";

        private readonly ISettingsService _settingsService;

        public DefaultPagesByRolesService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task SetDefaultPage(Guid roleId, string defaultPage)
        {
            var defaultPagesByRoles = await GetDefaultPagesByRoles();

            defaultPagesByRoles[roleId] = defaultPage;

            await _settingsService.SetSetting(DefaultPagesByRolesKey,
                JsonConvert.SerializeObject(defaultPagesByRoles));
        }

        public async Task<Dictionary<Guid, string>> GetDefaultPagesByRoles()
        {
            var settings = await _settingsService.GetSetting(DefaultPagesByRolesKey);

            return settings.TryDeserializeObject<Dictionary<Guid, string>>();
        }
    }
}
