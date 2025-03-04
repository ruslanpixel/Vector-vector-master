using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class ExpensesClientExtensions
    {
        public static async Task<Response<ExpenseGetModel>> CreateExpense(this ExpensesClient expensesClient, Guid stageId, Guid counterpartyId)
        {
            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };
            return await expensesClient.CreateExpense(stageId, expense);
        }
    }
}
