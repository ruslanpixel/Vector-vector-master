using MeisterSoft.Common.IntegrationTests;
using System;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class StagesData : BaseData
    {
        public readonly CreateStageModel stage1 = new CreateStageModel
        {
            Name = "Title1",
            StartDate = new DateTime(2018, 11, 30),
            EndDate = new DateTime(2018, 12, 5),
            Cost = 0,
            WorkingGroupCosts = 0,
            TravelExpenses = 0,
            IsSpecial = false
        };

        public readonly CreateStageModel stage2 = new CreateStageModel
        {
            Name = "Title2",
            StartDate = new DateTime(2018, 11, 30),
            EndDate = new DateTime(2018, 12, 5),
            Cost = 0,
            WorkingGroupCosts = 0,
            TravelExpenses = 0,
            IsSpecial = false
        };

        public readonly CreateStageModel stage3 = new CreateStageModel
        {
            Name = "Title3",
            StartDate = new DateTime(2018, 11, 30),
            EndDate = new DateTime(2018, 12, 5),
            Cost = 0,
            WorkingGroupCosts = 0,
            TravelExpenses = 0,
            IsSpecial = false
        };
    }
}
