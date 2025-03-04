using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models.Counterparies;
using System.Linq;

namespace MeisterSoft.Vector.Application.Queries
{
    //todo: убрать интерфейс
    public class GetAllCounterpartiesQuery : IGetAllCounterpartiesQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllCounterpartiesQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<IEnumerable<CounterpartyModel>> ExecuteAsync()
        {
            var counterparties = await _getQueryableQuery.Execute<Counterparty>()
                .OrderBy(counterparty => counterparty.FullName)
                .ToListAsync();

            return counterparties
                .Select(c => new CounterpartyModel(c))
                .ToArray();
        }
    }
}
