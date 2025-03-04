using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class ExpensesData : BaseData
    {
        public readonly ExpensePostModel expense1 = new ExpensePostModel
        {
            Name = "Expense1",
            Amount = 111m,
            Counterparty = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") }
        };

        public readonly ExpensePostModel expense2 = new ExpensePostModel
        {
            Name = "Expense2",
            Amount = 222,
            Counterparty = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") }
        };
    }
}
