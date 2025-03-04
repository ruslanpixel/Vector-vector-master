using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetAllCounterpartyIdsQuery : IGetAllCounterpartyIdsQuery
    {
        private readonly IGetQueryableQuery _getQueryable;

        public GetAllCounterpartyIdsQuery(IGetQueryableQuery getQueryable)
        {
            _getQueryable = getQueryable;
        }

        public async Task<IEnumerable<Guid>> ExecuteAsync()
        {
            return await _getQueryable.Execute<Counterparty>().Select(c => c.Id).ToListAsync();
        }
    }
}
