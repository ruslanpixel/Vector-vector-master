using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace MeisterSoft.Vector.The1c.Api
{
    public interface IZupClient
    {
        Task<IEnumerable<CounterpartyEntry>> GetAllCounterpartiesAsync();
        Task<IZupMetadata> GetMetadata();
        Task GetAnyRequest();
    }
}