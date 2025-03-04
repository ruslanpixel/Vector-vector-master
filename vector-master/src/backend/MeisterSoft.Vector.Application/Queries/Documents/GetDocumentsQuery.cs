using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Domain.Entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetDocumentsQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IPaginationApplicator _paginationApplicator;

        public GetDocumentsQuery(
            IGetQueryableQuery getQueryableQuery,
            IPaginationApplicator paginationApplicator)
        {
            _getQueryableQuery = getQueryableQuery;
            _paginationApplicator = paginationApplicator;
        }
        public async Task<DocumentInfoModel[]> ExecuteAsync()
        {
            IQueryable<Document> documentQuery = _getQueryableQuery.Execute<Document>();

            documentQuery = await _paginationApplicator.ApplyAsync(documentQuery);

            return await documentQuery
                 .Select(d => new DocumentInfoModel
                 {
                     Id = d.Id,
                     Size = d.Size,
                     Name = d.Name
                 })
                 .ToArrayAsync();
        }
    }
}
