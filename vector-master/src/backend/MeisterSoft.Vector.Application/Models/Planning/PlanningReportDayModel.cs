using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningReportDayModel
    {
        public DateTime Date { get; set; }

        public int PlannedMinutes { get; set; }

        public int ActualMinutes { get; set; }

        public string ServiceTaskShortName { get; set; }

        public PlanningReportDayModel()
        {

        }

        public PlanningReportDayModel(DateTime date, int plannedMinutes, int actualMinutes, string serviceTaskShortName)
        {
            Date = date;
            PlannedMinutes = plannedMinutes;
            ActualMinutes = actualMinutes;
            ServiceTaskShortName = serviceTaskShortName;
        }
    }
}
