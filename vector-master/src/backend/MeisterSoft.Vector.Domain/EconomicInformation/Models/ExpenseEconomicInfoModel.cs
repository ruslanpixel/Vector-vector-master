using MeisterSoft.Vector.Domain.Entities;
using System;

namespace MeisterSoft.Vector.Domain.EconomicInformation.Models
{
    public class ExpenseEconomicInfoModel
    {
        public Guid ExpenseId { get; set; }

        public decimal Amount { get; set; }

        public ExpenseEconomicInfoModel()
        {

        }

        public ExpenseEconomicInfoModel(StageExpense expense)
        {
            ExpenseId = expense.Id;
            Amount = expense.Amount;
        }
    }
}
