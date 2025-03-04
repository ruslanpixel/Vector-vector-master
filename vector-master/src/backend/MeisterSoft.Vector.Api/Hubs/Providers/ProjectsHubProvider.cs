using MeisterSoft.Vector.Api.Hubs.Models;
using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Infrastructure.HubProviders;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Hubs.Providers
{
    internal class ProjectsHubProvider : IProjectsHubProvider
    {
        private readonly IHubContext<ProjectsHub> _hubContext;

        public ProjectsHubProvider(IHubContext<ProjectsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Notify(Guid projectId, ProjectEconomicData economicData)
        {
            await _hubContext.Clients.Group(ProjectsHub.GetProjectGroupName(projectId))
                .SendAsync("ProjectUpdated", new ProjectUpdatedHubModel { ProjectId = projectId, EconomicData = economicData });
        }
    }
}
