using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    /// <summary>
    /// Эта модель используется GET/POST/PUT для передачи передачи диапозона дат для сущностей имеющих период
    /// </summary>
    [Obfuscation(Exclude = true)]
    public class DateRangeModel
    {
        [Required]
        public DateTime? Start { get; set; }

        [Required]
        public DateTime? End { get; set; }

        public DateRangeModel()
        {

        }

        public DateRangeModel(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
    }
}
