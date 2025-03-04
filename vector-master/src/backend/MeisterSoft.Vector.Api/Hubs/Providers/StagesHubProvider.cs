using MeisterSoft.Vector.Api.Hubs.Models;
using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Infrastructure.HubProviders;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Hubs.Providers
{
    internal class StagesHubProvider : IStagesHubProvider
    {
        private readonly IHubContext<StagesHub> _hubContext;

        public StagesHubProvider(IHubContext<StagesHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Notify(Guid stageId, StageEconomicData stageEconomicData)
        {
            await _hubContext.Clients.Group(StagesHub.GetStageGroupName(stageId))
                .SendAsync("StageUpdated", new StageUpdatedHubModel { StageId = stageId, EconomicData = stageEconomicData });
        }
    }
}
