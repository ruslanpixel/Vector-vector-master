using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Domain.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public class PlanningReportUpdater : IPlanningReportUpdater
    {
        private readonly IPlanningReportLegendStorage _planningReportDataStorage;
        private readonly PlanningReportLegendCalculator _planningReportDataCalculator;
        private readonly IPlanningReportDataStorage _planningReportStorage;
        private readonly PlanningReportDataCalculator _planningReportCalculator;

        public PlanningReportUpdater(
            IPlanningReportLegendStorage planningReportDataStorage,
            PlanningReportLegendCalculator planningReportDataCalculator,
            IPlanningReportDataStorage planningReportStorage,
            PlanningReportDataCalculator planningReportCalculator)
        {
            _planningReportDataStorage = planningReportDataStorage;
            _planningReportDataCalculator = planningReportDataCalculator;
            _planningReportStorage = planningReportStorage;
            _planningReportCalculator = planningReportCalculator;
        }

        public async Task UpdatePlanningReportAsync()
        {
            var planningReportData = await _planningReportDataCalculator.CalculateAsync();
            _planningReportDataStorage.SetPlanningReportLegend(planningReportData);

            var planningReport = await _planningReportCalculator.CalculateAsync();
            _planningReportStorage.SetPlanningReportData(planningReport);
        }
    }
}
