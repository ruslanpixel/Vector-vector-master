using System;
using System.Threading.Tasks;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class AnalyticsClient : BaseClient
    {
        public AnalyticsClient(HttpClientFacade client) : base(client, "projects")
        {

        }

        public async Task<Response<TotalEmployeeHoursModel[]>> GetEmployeeHours(Guid projectId)
        {
            return await Get<TotalEmployeeHoursModel[]>($"{projectId}/employee-hours");
        }

        public async Task<Response<TotalBalanceModel>> GetTotalBalance(Guid projectId)
        {
            return await Get<TotalBalanceModel>($"{projectId}/total-balance");
        }
    }
}
