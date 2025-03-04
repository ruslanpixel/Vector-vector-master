using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public class DeleteSoftDocumentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IDocumentContentsRepository _documentContentsRepository;
        private readonly IUpdateCommand _updateCommand;

        public DeleteSoftDocumentCommand(
            IGetByIdQuery getByIdQuery,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery,
            IDocumentContentsRepository documentContentsRepository,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
            _documentContentsRepository = documentContentsRepository;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid projectId, Guid documentId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            var document = await _getByIdQuery.ExecuteAsync<Document>(documentId);
            if (document == null)
                throw new EntityNotFoundException<Document>(documentId);

            var documentRelation = await _getQueryableQuery.Execute<ProjectDocumentSoftRelation>()
                .Where(dr => dr.ProjectId == projectId && dr.DocumentId == documentId)
                .FirstOrDefaultAsync();

            if (documentRelation == null)
            {
                throw new NotFoundException($"Not found \"soft\" relation with projectId='{projectId}' " +
                    $"and documentId='{documentId}'");
            }

            documentRelation.Delete();

            await _updateCommand.ExecuteAsync(documentRelation);

            //todo: перевести на событие RelationsToDocumentsDeletedEvent
            bool hasAnotherRelationsWithSomeDocument = await HasAnotherRelationsWithSomeDocument(documentId);
            if (hasAnotherRelationsWithSomeDocument == false)
            {
                document.Delete();
                await _updateCommand.ExecuteAsync(document);
                await _documentContentsRepository.DeleteDocumentContent(documentId);
            }
        }

        private async Task<bool> HasAnotherRelationsWithSomeDocument(Guid documentId)
        {
            return await _getQueryableQuery.Execute<DocumentRelation>()
                 .AnyAsync(dr => dr.DocumentId == documentId);
        }
    }
}
