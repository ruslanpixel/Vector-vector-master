using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Queries.Counterparties;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetCounterpartyValidatableQuery
    {
        private readonly IGetCounterpartyEntityByIdQuery _getByIdQuery;

        public GetCounterpartyValidatableQuery(IGetCounterpartyEntityByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<Counterparty> ExecuteAsync(CounterpartyModel counterpartyModel, string propertyName)
        {
            if (counterpartyModel == null || counterpartyModel.Id == Guid.Empty)
                throw new BadRequestException($"{propertyName} not set!");

            Counterparty counterparty = await _getByIdQuery.ExecuteAsync(counterpartyModel.Id);

            if (counterparty == null)
                throw new EntityNotFoundException<Counterparty>(counterpartyModel.Id);

            return counterparty;
        }
    }
}
