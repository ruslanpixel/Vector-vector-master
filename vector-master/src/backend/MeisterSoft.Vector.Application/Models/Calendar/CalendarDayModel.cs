using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class CalendarDayModel
    {
        public DateTime Date { get; set; }

        public string Description { get; set; }

        public bool IsHoliday { get; set; }

        public bool IsWeekend { get; set; }

        public int? ShortDayHours { get; set; }
    }
}
