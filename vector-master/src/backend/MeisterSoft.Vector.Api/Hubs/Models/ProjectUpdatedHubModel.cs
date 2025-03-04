using MeisterSoft.Vector.Application.Dto;
using System;

namespace MeisterSoft.Vector.Api.Hubs.Models
{
    public class ProjectUpdatedHubModel
    {
        public Guid ProjectId { get; set; }

        public ProjectEconomicData EconomicData { get; set; }
    }
}
