using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using MeisterSoft.Vector.The1c.Api.Models;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class ZupSettingsService
    {
        private static readonly string key = EnvironmentParameterName.ZupSettings;

        private readonly ISettingsService _settingsService;

        public ZupSettingsService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<ZupSettingsModel> GetZupSettings()
        {
            string value = await _settingsService.GetSetting(key);

            ZupSettingsModel settings = null;
            try
            {
                if (value != null)
                    settings = JsonConvert.DeserializeObject<ZupSettingsModel>(value);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Deserialize 'ZupSettingsModel' error!");
            }

            return settings;
        }

        public async Task SetZupSettings(ZupSettingsModel zupSettingsModel)
        {
            string value = JsonConvert.SerializeObject(zupSettingsModel);
            await _settingsService.SetSetting(key, value);
        }
    }
}
