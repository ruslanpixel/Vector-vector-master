using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public sealed class CalendarSchemeSettingsService : ICalendarSchemeSettingsService
    {
        private readonly ISettingsService _settingsService;

        public CalendarSchemeSettingsService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<CalendarSchemeModel> GetCalendarScheme()
        {
            string scheme = await _settingsService.GetSetting(EnvironmentParameterName.CalendarScheme);

            return JsonConvert.DeserializeObject<CalendarSchemeModel>(scheme);
        }
    }
}
