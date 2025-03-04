using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Commands
{
    public class SetSpecialDateCommand
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ICreateCommand _createCommand;
        private readonly IUpdateCommand _updateCommand;

        public SetSpecialDateCommand(
            IGetQueryableQuery getQueryableQuery,
            ICreateCommand createCommand,
            IUpdateCommand updateCommand)
        {
            _getQueryableQuery = getQueryableQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand; 
        }

        public async Task ExecuteAsync(CalendarDayModel model)
        {
            CalendarDay calendarDay = await _getQueryableQuery.Execute<CalendarDay>()
                .FirstOrDefaultAsync(d => d.Day.Date == model.Date.Date);

            if (calendarDay == null)
            {
                calendarDay = new CalendarDay
                {
                    Day = model.Date,
                    Description = model.Description,
                    IsHoliday = model.IsHoliday,
                    IsWeekend = model.IsWeekend,
                    ShortDayHours = model.ShortDayHours
                };

                await _createCommand.ExecuteAsync(calendarDay);

                return;
            }

            calendarDay.Day = model.Date;
            calendarDay.Description = model.Description;
            calendarDay.IsHoliday = model.IsHoliday;
            calendarDay.IsWeekend = model.IsWeekend;
            calendarDay.ShortDayHours = model.ShortDayHours;

            await _updateCommand.ExecuteAsync(calendarDay);
        }
    }
}
