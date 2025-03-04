using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class DomainSchemeTimeService : IDomainSchemeTimeService
    {
        private readonly ICalendarSchemeSettingsService _calendarSchemeSettingsService;

        public DomainSchemeTimeService(ICalendarSchemeSettingsService calendarSchemeSettingsService)
        {
            _calendarSchemeSettingsService = calendarSchemeSettingsService;
        }

        public async Task<int> GetSchemeTime()
        {
            var scheme = await _calendarSchemeSettingsService.GetCalendarScheme();

            return scheme.WorkingHours * 60;
        }
    }
}
