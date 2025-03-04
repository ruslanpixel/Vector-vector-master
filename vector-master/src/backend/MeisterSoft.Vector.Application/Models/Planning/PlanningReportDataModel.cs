using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    [Obfuscation(Exclude = true)]
    public class PlanningReportDataModel
    {
        public Guid UserTaskId { get; set; }

        public Guid TaskId { get; set; }

        public Guid UserId { get; set; }

        public PlanningReportDayModel[] Days { get; set; }

        public PlanningReportDataModel()
        {

        }

        public PlanningReportDataModel(Guid userTaskId, Guid taskId, Guid userId, PlanningReportDayModel[] days)
        {
            UserTaskId = userTaskId;
            TaskId = taskId;
            UserId = userId;
            Days = days;
        }
    }
}
