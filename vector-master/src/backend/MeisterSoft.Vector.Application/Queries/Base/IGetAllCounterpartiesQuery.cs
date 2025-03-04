using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.Counterparies;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetAllCounterpartiesQuery
    {
        Task<IEnumerable<CounterpartyModel>> ExecuteAsync();
    }
}
