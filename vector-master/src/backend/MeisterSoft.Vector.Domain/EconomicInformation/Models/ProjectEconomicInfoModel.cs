using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.EconomicInformation.Models
{
    public class ProjectEconomicInfoModel
    {
        public Guid ProjectId { get; set; }

        public ICollection<StageEconomicInfoModel> Stages { get; set; } = new List<StageEconomicInfoModel>();

        public decimal TotalCostOfContractWithoutVac { get; set; }
        
        public decimal ContractBalance => TotalCostOfContractWithoutVac - Realization;

        public decimal? ContractProfitability
        {
            get
            {
                decimal totalGrossProfitsByAllStages = Stages.Sum(s => s.GrossProfit);
                decimal totalTotalExpensesByAllStages = Stages.Sum(s => s.TotalExpenses);

                decimal? contractProfitability = null;

                if (totalTotalExpensesByAllStages != 0)
                    contractProfitability = totalGrossProfitsByAllStages / totalTotalExpensesByAllStages;

                return contractProfitability;
            }
        }

        public decimal Realization => Stages.Sum(s => s.TotalCostOfActs);
        
        public ProjectEconomicInfoModel()
        {

        }

        public ProjectEconomicInfoModel(Project project)
        {
            ProjectId = project.Id;

            //todo: после переноса income в project убрать 
            TotalCostOfContractWithoutVac = project.Stages
                .Where(s => s.IsRootStage())
                .Select(s => s.Incomes.First())
                .Select(i => i.Amount)
                .First();

            Stages = project.Stages
                .Where(stage => !stage.IsDeleted)
                .Where(stage => stage.IsRootStage() == false) //так как там сейчас лежит project.income
                .Select(s => new StageEconomicInfoModel(s))
                .ToArray();
        }
    }
}
