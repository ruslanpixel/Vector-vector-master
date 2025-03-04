using Newtonsoft.Json;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using System.Linq;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;

namespace MeisterSoft.Vector.Application.Commands
{
    public class SetSchemeCommand
    {
        private readonly ISettingsService _settingsService;

        public SetSchemeCommand(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task ExecuteAsync(CalendarSchemeModel calendarSchemeModel)
        {
            if (calendarSchemeModel.Days.Count() != 7)
                throw new BadRequestException("In the scheme of days there should be exactly 7");

            string value = JsonConvert.SerializeObject(calendarSchemeModel);
                        await _settingsService.SetSetting(EnvironmentParameterName.CalendarScheme, value);
        }
    }
}
