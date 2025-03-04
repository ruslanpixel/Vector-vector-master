using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public class WorkingTimeService
    {
        private readonly ICalendarSchemeSettingsService _calendarSchemeSettingsService;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public WorkingTimeService(
            ICalendarSchemeSettingsService calendarSchemeSettingsService,
            IGetQueryableQuery getQueryableQuery)
        {
            _calendarSchemeSettingsService = calendarSchemeSettingsService;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Dictionary<DateTime, int>> GetWorkingMinutes(DateTime from, DateTime to)
        {
            const int MinutesInHour = 60;

            var scheme = await _calendarSchemeSettingsService.GetCalendarScheme();

            int defaultWorkingMinutes = scheme.WorkingHours * MinutesInHour;

            var days = await _getQueryableQuery.Execute<CalendarDay>()
                .Where(calendarDay => calendarDay.Day.Date >= from && calendarDay.Day.Date <= to)
                .Select(calendarDay => new
                {
                    calendarDay.Day.Date,
                    Hours = calendarDay.IsWeekend ? 0 : calendarDay.ShortDayHours * MinutesInHour
                        ?? defaultWorkingMinutes
                })
                .ToDictionaryAsync(a => a.Date, a => a.Hours);

            foreach (var date in (from, to).ToRange())
            {
                int workingHoursByScheme = scheme.Days.First(day => day.Key
                    == (int)date.DayOfWeek).IsWeekend ? 0 : defaultWorkingMinutes;
                days.TryAdd(date, workingHoursByScheme);
            }

            return days;
        }

        public async Task<int> GeTotalWorkingMinutes(DateTime from, DateTime to)
        {
            return (await GetWorkingMinutes(from, to)).Sum(kvp => kvp.Value);
        }
    }
}
