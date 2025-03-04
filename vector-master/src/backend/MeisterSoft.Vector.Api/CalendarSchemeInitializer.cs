using Microsoft.Extensions.Options;
using MeisterSoft.Vector.Application.Models;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application;
using Newtonsoft.Json;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;

namespace MeisterSoft.Vector.Api
{
    public class CalendarSchemeInitializer
    {
        private readonly CalendarSchemeModel _defaultCalendarScheme;
        private readonly ISettingsService _settingsService;

        public CalendarSchemeInitializer(
            ISettingsService settingsService,
            IOptions<CalendarSchemeModel> options)
        {
            _defaultCalendarScheme = options.Value;
            _settingsService = settingsService;
        }

        public async Task Initialize()
        {
            string value = await _settingsService.GetSetting(EnvironmentParameterName.CalendarScheme);

            if (value == null)
            {
                value = JsonConvert.SerializeObject(_defaultCalendarScheme);
                await _settingsService.SetSetting(EnvironmentParameterName.CalendarScheme, value);
            }
        }
    }
}
