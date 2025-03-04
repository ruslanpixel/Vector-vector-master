using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Stages
{
    public class DetachDocumentsFromStageCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IExistsQuery _existsQuery;
        private readonly IUpdateCommand _updateCommand;

        public DetachDocumentsFromStageCommand(
            IGetByIdQuery getByIdQuery,
            IExistsQuery existsQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _existsQuery = existsQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid stageId, IEnumerable<Guid> documentIds)
        {
            if (await _existsQuery.ExecuteAsync<Document>(documentIds) == false)
                throw new NotFoundException("documentIds contains nonexistent id");

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId,
                $"{nameof(Stage.DocumentRelations)}");

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            stage.DetachDocuments(documentIds);

            await _updateCommand.ExecuteAsync(stage);
        }
    }
}
