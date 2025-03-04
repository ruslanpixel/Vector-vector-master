using MeisterSoft.Vector.Domain.EconomicInformation.Models;

namespace MeisterSoft.Vector.Application.Dto
{
    public class StageEconomicData
    {
        /// <summary>
        /// Всего стоимость актов
        /// </summary>
        public decimal TotalCostOfActs { get; set; }

        /// <summary>
        /// Остаток по этапу
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Всего расходов по этапу
        /// </summary>
        public decimal TotalExpenses { get; set; }

        /// <summary>
        /// Рентабельность по этапу
        /// </summary>
        public decimal? Profitability { get; set; }

        /// <summary>
        /// Валовая прибыль по этапу
        /// </summary>
        public decimal GrossProfit { get; set; }

        /// <summary>
        /// Субподрядные расходы
        /// </summary>
        public decimal SubcontractingCosts { get; set; }

        /// <summary>
        /// Стоимость этапа
        /// </summary>
        public decimal Cost { get; set; }

        /// <summary>
        /// Командировочные расходы
        /// </summary>
        public decimal TravelExpenses { get; set; }

        /// <summary>
        /// Затраты на рабочую группу
        /// </summary>
        public decimal WorkingGroupCosts { get; set; }

        public StageEconomicData()
        {

        }

        public StageEconomicData(StageEconomicInfoModel stage)
        {
            Balance = stage.Balance;
            Cost = stage.Cost;
            GrossProfit = stage.GrossProfit;
            Profitability = stage.Profitability;
            SubcontractingCosts = stage.SubcontractingCosts;
            TotalCostOfActs = stage.TotalCostOfActs;
            TotalExpenses = stage.TotalExpenses;
            TravelExpenses = stage.TravelExpenses;
            WorkingGroupCosts = stage.WorkingGroupCosts;
        }
    }
}
