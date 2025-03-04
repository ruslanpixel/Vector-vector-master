using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.EconomicInformation.Models
{
    public class StageEconomicInfoModel
    {
        public Guid StageId { get; set; }

        public ICollection<IncomeEconomicInfoModel> Incomes { get; set; } = new List<IncomeEconomicInfoModel>();

        public ICollection<ExpenseEconomicInfoModel> Expenses { get; set; } = new List<ExpenseEconomicInfoModel>();

        public decimal WorkingGroupCosts { get; set; }

        public decimal TravelExpenses { get; set; }

        public decimal Cost { get; set; }


        public decimal Balance => Cost - TotalCostOfActs;

        public decimal GrossProfit => Cost - TotalExpenses;

        public decimal? Profitability
        {
            get
            {
                decimal? profitabilityByStage = null;

                if (TotalExpenses != 0)
                    profitabilityByStage = GrossProfit / TotalExpenses;

                return profitabilityByStage;
            }
        }

        public decimal SubcontractingCosts => Expenses.Sum(e => e.Amount);

        public decimal TotalCostOfActs => Incomes.Sum(i => i.Amount);

        public decimal TotalExpenses => WorkingGroupCosts + TravelExpenses + SubcontractingCosts;


        public StageEconomicInfoModel()
        {

        }

        public StageEconomicInfoModel(Stage stage)
        {
            StageId = stage.Id;
            WorkingGroupCosts = stage.WorkingGroupCosts;
            TravelExpenses = stage.TravelExpenses;
            Cost = stage.Cost;

            Incomes = stage.Incomes
                .Where(income => !income.IsDeleted)
                .Select(income => new IncomeEconomicInfoModel(income))
                .ToArray();

            Expenses = stage.Expenses
                .Where(expense => !expense.IsDeleted)
               .Select(expense => new ExpenseEconomicInfoModel(expense))
               .ToArray();
        }
    }
}
