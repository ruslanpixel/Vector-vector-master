using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using System.Linq;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetAllSpecialDatesQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllSpecialDatesQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<CalendarDayModel[]> ExecuteAsync()
        {
            var days = await _getQueryableQuery.Execute<CalendarDay>()
                .AsNoTracking()
                .ToArrayAsync();

            return days.Select(d => new CalendarDayModel
            {
                Date = d.Day.ToUniversalTime(),
                Description = d.Description,
                IsHoliday = d.IsHoliday,
                IsWeekend = d.IsWeekend,
                ShortDayHours = d.ShortDayHours
            }).ToArray();
        }
    }
}