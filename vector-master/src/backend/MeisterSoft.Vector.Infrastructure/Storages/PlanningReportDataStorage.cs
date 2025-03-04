using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Planning;
using Microsoft.Extensions.Caching.Memory;

namespace MeisterSoft.Vector.Infrastructure.Storages
{
    public class PlanningReportDataStorage : IPlanningReportDataStorage
    {
        private const string key = "planning-report-data";

        private readonly IMemoryCache _memoryCache;

        public PlanningReportDataStorage(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public PlanningReportDataModel[] GetPlanningReportData()
        {
            return _memoryCache.Get<PlanningReportDataModel[]>(key);
        }

        public void SetPlanningReportData(PlanningReportDataModel[] data)
        {
            _memoryCache.Set(key, data);
        }
    }
}
