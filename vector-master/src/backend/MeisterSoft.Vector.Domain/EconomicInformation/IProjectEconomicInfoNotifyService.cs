using MeisterSoft.Vector.Domain.EconomicInformation.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EconomicInformation
{
    public interface IProjectEconomicInfoNotifyService
    {
        Task ProjectChanged(ProjectEconomicInfoModel project);
        Task StageChanged(StageEconomicInfoModel stage);
    }
}
