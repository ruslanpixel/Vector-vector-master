using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    // It's internal query
    public class GetDocumentsByQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IPaginationApplicator _paginationApplicator;

        public GetDocumentsByQuery(
            IGetQueryableQuery getQueryableQuery,
            IPaginationApplicator paginationApplicator)
        {
            _getQueryableQuery = getQueryableQuery;
            _paginationApplicator = paginationApplicator;
        }
        public async Task<DocumentInfoModel[]> ExecuteAsync(Expression<Func<DocumentRelation, bool>> condition)
        {
            IQueryable<Document> documentQuery = _getQueryableQuery.Execute<DocumentRelation>()
              .Where(condition)
              .Where(dr => dr.Document != null)
              .Select(dr => dr.Document);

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
