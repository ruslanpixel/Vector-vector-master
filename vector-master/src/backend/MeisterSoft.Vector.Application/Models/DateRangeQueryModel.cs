using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    //todo: сделать всё nullable
    [Obfuscation(Exclude = true)]
    public class DateRangeQueryModel
    {
        [Required]
        public DateTime From { get; set; }

        [Required]
        public DateTime To { get; set; }
    }
}
