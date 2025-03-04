using MeisterSoft.Vector.Domain.Entities;
using System;

namespace MeisterSoft.Vector.Domain.EconomicInformation.Models
{
    public class IncomeEconomicInfoModel
    {
        public Guid IncomeId { get; set; }

        public decimal Amount { get; set; }

        public IncomeEconomicInfoModel()
        {

        }

        public IncomeEconomicInfoModel(StageIncome income)
        {
            IncomeId = income.Id;
            Amount = income.Amount;
        }
    }
}
