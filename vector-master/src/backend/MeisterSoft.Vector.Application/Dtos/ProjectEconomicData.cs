using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EconomicInformation.Models;

namespace MeisterSoft.Vector.Application.Dto
{
    public class ProjectEconomicData
    {
        /// <summary>
        /// Рентабельность по договору 
        /// </summary>
        public decimal? ContractProfitability { get; set; }

        /// <summary>
        /// Реализация
        /// </summary>
        public decimal Realization { get; set; }

        /// <summary>
        /// Остаток по договору
        /// </summary>
        public decimal ContractBalance { get; set; }

        /// <summary>
        /// Стоимость по договору всего без НДС
        /// </summary>
        public decimal TotalCostOfContractWithoutVac { get; set; }

        public ProjectEconomicData()
        {

        }

        public ProjectEconomicData(ProjectEconomicInfoModel project)
        {
            ContractBalance = project.ContractBalance;
            ContractProfitability = project.ContractProfitability;
            Realization = project.Realization;
            TotalCostOfContractWithoutVac = project.TotalCostOfContractWithoutVac;
        }
    }
}
