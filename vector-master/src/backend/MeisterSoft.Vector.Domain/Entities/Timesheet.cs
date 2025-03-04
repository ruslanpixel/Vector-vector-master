using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    [Obsolete]
    public class Timesheet : Entity
    {
        [Obsolete]
        public TimesheetStatus Status { get; set; }

        [Obsolete]
        public UserTaskRelation UserTaskRelation { get; set; }

        [Obsolete]
        public int PlannedHours { get; set; }

        [Obsolete]
        public int ActualHours { get; set; }
    }
}
