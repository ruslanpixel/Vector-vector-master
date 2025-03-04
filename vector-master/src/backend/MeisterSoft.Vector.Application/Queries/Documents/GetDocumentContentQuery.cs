using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Documents
{
    public class GetDocumentContentQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IDocumentContentsRepository _documentContentsRepository;

        public GetDocumentContentQuery(
            IGetByIdQuery getByIdQuery,
            IDocumentContentsRepository documentContentsRepository)
        {
            _getByIdQuery = getByIdQuery;
            _documentContentsRepository = documentContentsRepository;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid documentId)
        {
            var document = await _getByIdQuery.ExecuteAsync<Document>(documentId);

            if (document == null)
                throw new EntityNotFoundException<Document>(documentId);

            var stream = await _documentContentsRepository.GetDocumentContent(documentId);

            return (fileName: document.Name, stream: stream);
        }
    }
}
