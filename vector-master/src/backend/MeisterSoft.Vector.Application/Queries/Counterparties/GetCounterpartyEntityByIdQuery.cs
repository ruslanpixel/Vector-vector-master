using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;

namespace MeisterSoft.Vector.Application.Queries.Counterparties
{
    //todo: перейти на IGetByIdQuery после использования нормального mock data db
    public class GetCounterpartyEntityByIdQuery : IGetCounterpartyEntityByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetCounterpartyEntityByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<Counterparty> ExecuteAsync(Guid counterpartyId)
        {
            return await _getByIdQuery.ExecuteAsync<Counterparty>(counterpartyId);
        }
    }
}
