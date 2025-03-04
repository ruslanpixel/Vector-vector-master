using Newtonsoft.Json;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;

namespace MeisterSoft.Vector.Application.Queries
{
    public sealed class GetSchemeQuery
    {
        private readonly ISettingsService _settingsService;

        public GetSchemeQuery(
            ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<CalendarSchemeModel> ExecuteAsync()
        {
            string scheme = await _settingsService.GetSetting(EnvironmentParameterName.CalendarScheme);

            return JsonConvert.DeserializeObject<CalendarSchemeModel>(scheme);
        }
    }
}
