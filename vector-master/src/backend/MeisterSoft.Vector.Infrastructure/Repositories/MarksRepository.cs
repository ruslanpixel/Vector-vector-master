using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class MarksRepository : IMarksRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public MarksRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid?> GetParentMarkId(Guid partMarkId)
        {
            return await _getQueryableQuery.Execute<Mark>()
                .Where(mark => mark.Id == partMarkId)
                .Select(mark => mark.ParentMarkId)
                .FirstOrDefaultAsync();
        }

        public async Task<(string formula, bool isEnabled)> GetFormulaByMark(Guid markId)
        {
            var value = await _getQueryableQuery.Execute<Mark>()
                .Where(mark => mark.Id == markId)
                .Select(mark => new
                {
                    mark.Formula,
                    mark.IsFormulaEnabled
                })
                .FirstOrDefaultAsync();

            return (value.Formula, value.IsFormulaEnabled);
        }
    }
}
