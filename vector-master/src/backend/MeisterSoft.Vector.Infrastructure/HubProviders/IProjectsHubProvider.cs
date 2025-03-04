using MeisterSoft.Vector.Application.Dto;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.HubProviders
{
    public interface IProjectsHubProvider
    {
        Task Notify(Guid projectId, ProjectEconomicData economicData);
    }
}
