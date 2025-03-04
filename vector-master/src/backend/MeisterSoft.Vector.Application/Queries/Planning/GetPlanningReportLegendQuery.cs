using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Services;
using Serilog;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public class GetPlanningReportLegendQuery
    {
        private readonly IPlanningReportLegendStorage _planningReportLegendStorage;
        private readonly PlanningReportLegendCalculator _planningReportLegendCalculator;

        public GetPlanningReportLegendQuery(
            IPlanningReportLegendStorage planningReportLegendStorage,
            PlanningReportLegendCalculator planningReportLegendCalculator)
        {
            _planningReportLegendStorage = planningReportLegendStorage;
            _planningReportLegendCalculator = planningReportLegendCalculator;
        }

        public async Task<PlanningReportLegendModel[]> ExecuteAsync()
        {
            var legend = _planningReportLegendStorage.GetPlanningReportLegend();

            if (legend == null)
            {
                Log.Warning($"Method {nameof(IPlanningReportLegendStorage.GetPlanningReportLegend)} of storage " +
                    $"{nameof(IPlanningReportLegendStorage)} suddenly returned null!");

                legend = await _planningReportLegendCalculator.CalculateAsync();

                _planningReportLegendStorage.SetPlanningReportLegend(legend);
            }

            return legend;
        }
    }
}
