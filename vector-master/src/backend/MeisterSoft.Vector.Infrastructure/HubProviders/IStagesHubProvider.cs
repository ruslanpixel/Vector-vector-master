using MeisterSoft.Vector.Application.Dto;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.HubProviders
{
    public interface IStagesHubProvider
    {
        Task Notify(Guid stageId, StageEconomicData stageEconomicData);
    }
}
