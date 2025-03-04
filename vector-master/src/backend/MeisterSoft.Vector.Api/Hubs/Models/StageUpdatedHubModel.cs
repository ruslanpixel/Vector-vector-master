using MeisterSoft.Vector.Application.Dto;
using System;

namespace MeisterSoft.Vector.Api.Hubs.Models
{
    public class StageUpdatedHubModel
    {
        public Guid StageId { get; set; }

        public StageEconomicData EconomicData { get; set; }
    }
}
