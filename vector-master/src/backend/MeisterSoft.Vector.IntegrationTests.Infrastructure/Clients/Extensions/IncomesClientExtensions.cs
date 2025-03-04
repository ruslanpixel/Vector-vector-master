using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class IncomesClientExtensions
    {
        public static async Task<Response<IncomeGetModel>> CreateIncome(this IncomesClient incomesClient, Guid stageId)
        {
            var income = ModelFactory.Create<IncomePostModel>();

            return await incomesClient.CreateIncome(stageId, income);
        }
    }
}
