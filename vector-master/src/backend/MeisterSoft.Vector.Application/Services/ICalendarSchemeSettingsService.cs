using MeisterSoft.Vector.Application.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public interface ICalendarSchemeSettingsService
    {
        Task<CalendarSchemeModel> GetCalendarScheme();
    }
}