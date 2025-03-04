using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Models
{
    public class EmployeeDateModel
    {
        public DateTime Date { get; set; }

        public int AcceptStatus { get; set; }

        public int WorkingMinutes { get; set; }

        public int ActualMinutes { get; set; }

        public int PlannedMinutes { get; set; }

        public bool IsOffDay { get; set; }
        
        public int CommentsCount { get; set; }

        public string ServiceTaskShortName { get; set; }

        public int TotalPlannedMinutes { get; set; }        
    }
}
