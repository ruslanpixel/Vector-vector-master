using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class TotalEmployeeHoursModel
    {
        public AuthUserModel Employee { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalActualMinutes { get; set; }
    }
}
