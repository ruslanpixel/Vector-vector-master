using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.Documents
{
    public sealed class GetDocumentByIdQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetDocumentByIdQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<DocumentInfoModel> ExecuteAsync(Guid documentId)
        {
            var documentWithoutContent = await _getQueryableQuery.Execute<Document>()
                .Select(document => new DocumentInfoModel
                {
                    Id = document.Id,
                    Name = document.Name,
                    Size = document.Size,
                }).FirstOrDefaultAsync(d => d.Id == documentId);

            if (documentWithoutContent == null)
                throw new EntityNotFoundException<Document>(documentId);

            return documentWithoutContent;
        }
    }
}
