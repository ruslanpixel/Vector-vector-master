using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class ReportsClient : BaseClient
    {
        public ReportsClient(HttpClientFacade client) : base(client, "reports")
        {

        }

        public async Task<Response> GetActualHoursReport(DateTime from, DateTime to)
        {
            return await Get($"actual-hours?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }
    }
}
