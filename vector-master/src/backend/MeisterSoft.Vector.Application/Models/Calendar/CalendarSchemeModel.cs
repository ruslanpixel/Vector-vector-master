using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class CalendarSchemeModel
    {
        [Required]
        public IEnumerable<CalendarSchemeDayModel> Days { get; set; }

        [Required]
        public int WorkingHours { get; set; }
    }
}
