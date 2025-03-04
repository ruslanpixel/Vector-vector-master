using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Planning;
using Microsoft.Extensions.Caching.Memory;

namespace MeisterSoft.Vector.Infrastructure.Storages
{
    public class PlanningReportLegendStorage : IPlanningReportLegendStorage
    {
        private const string key = "planning-report-legend";

        private readonly IMemoryCache _memoryCache;

        public PlanningReportLegendStorage(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void SetPlanningReportLegend(PlanningReportLegendModel[] models)
        {
            _memoryCache.Set(key, models);
        }

        public PlanningReportLegendModel[] GetPlanningReportLegend()
        {
            return _memoryCache.Get<PlanningReportLegendModel[]>(key);
        }
    }
}
