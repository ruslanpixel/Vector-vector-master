using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public class AttachDocumentsToProjectCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IExistsQuery _existsQuery;
        private readonly IUpdateCommand _updateCommand;

        public AttachDocumentsToProjectCommand(
            IGetByIdQuery getByIdQuery,
            IExistsQuery existsQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _existsQuery = existsQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid projectId, IEnumerable<Guid> documentIds)
        {
            if (await _existsQuery.ExecuteAsync<Document>(documentIds) == false)
                throw new NotFoundException("documentIds contains nonexistent id");

            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId,
                $"{nameof(Stage.DocumentRelations)}");

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            project.AttachDocuments(documentIds);

            await _updateCommand.ExecuteAsync(project);
        }
    }
}
