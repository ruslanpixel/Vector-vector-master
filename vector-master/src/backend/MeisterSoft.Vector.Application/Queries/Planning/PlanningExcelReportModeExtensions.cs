namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public static class PlanningExcelReportModeExtensions
    {
        public static string Translate(this PlanningExcelReportMode mode)
        {
            switch (mode)
            {
                case PlanningExcelReportMode.PlannedTime:
                    return "Только запланированное";
                case PlanningExcelReportMode.ActualTime:
                    return "Только списанное";
                default:
                    return string.Empty;
            }
        }
    }
}
