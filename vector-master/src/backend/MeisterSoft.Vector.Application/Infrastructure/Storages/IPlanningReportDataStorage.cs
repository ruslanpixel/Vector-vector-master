using MeisterSoft.Vector.Application.Models.Planning;

namespace MeisterSoft.Vector.Application.Infrastructure.Storages
{
    public interface IPlanningReportDataStorage
    {
        void SetPlanningReportData(PlanningReportDataModel[] data);
        PlanningReportDataModel[] GetPlanningReportData();
    }
}
