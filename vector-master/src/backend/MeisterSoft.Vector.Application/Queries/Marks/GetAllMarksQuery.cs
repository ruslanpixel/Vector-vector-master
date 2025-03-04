using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Marks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public class GetAllMarksQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllMarksQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ActionResult<MarkListModel[]>> ExecuteAsync()
        {
            var marks = await _getQueryableQuery.Execute<Mark>()
                .Include(m => m.ParentMark)
                .AsNoTracking()
                .ToArrayAsync();

            return marks
                .Select(mark => new MarkListModel(mark))
                .ToArray();
        }
    }
}
