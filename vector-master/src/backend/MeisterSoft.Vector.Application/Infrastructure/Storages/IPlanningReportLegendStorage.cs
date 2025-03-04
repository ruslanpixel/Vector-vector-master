using MeisterSoft.Vector.Application.Models.Planning;

namespace MeisterSoft.Vector.Application.Infrastructure.Storages
{
    public interface IPlanningReportLegendStorage
    {
        void SetPlanningReportLegend(PlanningReportLegendModel[] models);
        PlanningReportLegendModel[] GetPlanningReportLegend();
    }
}
