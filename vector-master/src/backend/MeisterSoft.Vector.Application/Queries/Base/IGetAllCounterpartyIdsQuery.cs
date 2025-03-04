using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetAllCounterpartyIdsQuery
    {
        Task<IEnumerable<Guid>> ExecuteAsync();
    }
}
