using MeisterSoft.Vector.Domain.EconomicInformation.Models;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EconomicInformation
{
    public interface IProjectEconomicInfoStorage
    {
        Task<ProjectEconomicInfoModel> GetProject(Guid projectId);
        Task SaveProject(ProjectEconomicInfoModel project);
    }
}
