using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class DatePeriodQueryModel
    {
        [Required]
        public DateTime? From { get; set; }

        [Required]
        public DateTime? To { get; set; }

        public DatePeriodQueryModel()
        {

        }

        public DatePeriodQueryModel(DateTime from, DateTime to)
        {
            From = from;
            To = to;
        }
    }
}
