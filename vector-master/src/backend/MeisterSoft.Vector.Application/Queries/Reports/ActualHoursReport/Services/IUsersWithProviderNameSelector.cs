using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services
{
    public interface IUsersWithProviderNameSelector
    {
        Task<IEnumerable<UserWithProviderName>> GetUsersWithProviderName();
    }
}
