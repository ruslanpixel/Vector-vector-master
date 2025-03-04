using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Counterparties
{
    public interface IGetCounterpartyEntityByIdQuery
    {
        Task<Counterparty> ExecuteAsync(Guid counterpartyId);
    }
}
