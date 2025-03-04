using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Planning;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class PlanningReportClient : BaseClient
    {
        public PlanningReportClient(HttpClientFacade client) : base(client, "planningReport")
        {

        }

        public async Task<Response<PlanningReportLegendModel[]>> GetLegend()
        {
            return await Get<PlanningReportLegendModel[]>($"legend");
        }

        public async Task<Response<PlanningReportDataModel[]>> GetData(DateTime from, DateTime to)
        {
            return await Get<PlanningReportDataModel[]>($"data?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }
    }
}
