using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class CalendarDay : Entity
    {
        public DateTime Day { get; set; }

        public bool IsHoliday { get; set; }

        public bool IsWeekend { get; set; }

        public string Description { get; set; }

        public int? ShortDayHours { get; set; }
    }
}
