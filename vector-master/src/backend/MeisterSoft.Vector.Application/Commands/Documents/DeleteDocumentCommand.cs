using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Documents
{
    public sealed class DeleteDocumentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDocumentContentsRepository _documentContentsRepository;

        public DeleteDocumentCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand,
            IDocumentContentsRepository documentContentsRepository)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _documentContentsRepository = documentContentsRepository;
        }

        public async Task ExecuteAsync(Guid documentId)
        {
            var document = await _getByIdQuery.ExecuteAsync<Document>(documentId);

            if (document == null)
                throw new EntityNotFoundException<Document>(documentId);

            document.Delete();

            await _updateCommand.ExecuteAsync(document);

            await _documentContentsRepository.DeleteDocumentContent(documentId);
        }
    }
}
