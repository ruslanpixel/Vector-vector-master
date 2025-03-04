using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class IncomesRepository : IIncomesRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public IncomesRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid> GetProjectByIncome(Guid incomeId)
        {
            return await _getQueryableQuery.Execute<StageIncome>()
                .Where(income => income.Id == incomeId)
                .Select(income => income.Stage.ProjectId)
                .FirstOrDefaultAsync();
        }
    }
}
