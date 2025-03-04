using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Common.IntegrationTests;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class CalendarClient : BaseClient
    {
        public CalendarClient(HttpClientFacade client) : base(client, "calendar")
        {

        }

        public async Task<Response> SetScheme(CalendarSchemeModel calendarSchemePostModel)
        {
            return await Post("scheme", calendarSchemePostModel);
        }

        public async Task<Response<CalendarSchemeModel>> GetScheme()
        {
            return await Get<CalendarSchemeModel>("scheme");
        }

        public async Task<Response<CalendarDayModel>> AddExCalendarDay(CalendarDayModel model)
        {
            return await Post<CalendarDayModel>("ex-special-dates", model);
        }

        public async Task<Response<CalendarDayModel[]>> GetExSpecialDays()
        {
            return await Get<CalendarDayModel[]>("ex-special-dates");
        }
    }
}
