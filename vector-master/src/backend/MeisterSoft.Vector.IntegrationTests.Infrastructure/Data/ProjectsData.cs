using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class ProjectsData : BaseData
    {
        public readonly ProjectPostModel projectToCreate1 = new ProjectPostModel
        {
            Code = "Code1",
            StartDate = new DateTime(2018, 11, 30),
            EndDate = new DateTime(2018, 12, 5),
            Name = "Name1",
            Income = 333,
            Currency = "$",
            ContractDate = new DateTime(2018, 12, 5),
            ContractNumber = "####",
            Customer = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") },
            AllowedUserIds = new[] { Guid.Parse("11111111-1111-1111-1111-111111111111") }
        };

        public readonly ProjectPostModel projectToCreate2 = new ProjectPostModel
        {
            Code = "Code2",
            StartDate = new DateTime(2018, 11, 30),
            EndDate = new DateTime(2018, 12, 5),
            Name = "Name2",
            Income = 111,
            Currency = "$",
            ContractDate = new DateTime(2018, 12, 5),
            ContractNumber = "####",
            Customer = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") },
            AllowedUserIds = new[] { Guid.Parse("11111111-1111-1111-1111-111111111111") }
        };
    }
}
