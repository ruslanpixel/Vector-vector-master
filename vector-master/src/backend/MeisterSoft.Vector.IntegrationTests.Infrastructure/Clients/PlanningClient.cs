using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Models.Planning.TimeFund;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class PlanningClient : BaseClient
    {
        public PlanningClient(HttpClientFacade client) : base(client, "planning")
        {

        }

        public async Task<Response<PlanningItemModel[]>> GetItems(DateTime from, DateTime to)
        {
            return await Get<PlanningItemModel[]>($"items?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<TeamWithUsersTimeModel[]>> GetAvailableUsers(Guid stageMarkId,
            DateTime from, DateTime to)
        {
            return await Get<TeamWithUsersTimeModel[]>(
                $"available-users?stageMarkId={stageMarkId}&from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<TimeFundModel>> GetTimeFund(DateTime from, DateTime to)
        {
            return await Get<TimeFundModel>($"time-fund?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<PlanningModel>> GetPlanning(PlannedFiltersModel plannedFiltersModel)
        {
            return await Post<PlanningModel>($"", plannedFiltersModel);
        }
    }
}
