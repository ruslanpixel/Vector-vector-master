using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public class DeleteStageMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateStageMarkCommand;

        public DeleteStageMarkCommand(
             IGetByIdQuery getByIdQuery,
             IUpdateCommand updateStageMarkCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateStageMarkCommand = updateStageMarkCommand;
        }

        public async Task ExecuteAsync(Guid stageMarkId)
        {
            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId,
                nameof(StageMark.StageMarkTeamRelations),
                nameof(StageMark.ParameterValues),
                nameof(StageMark.StageTasks));

            if (stageMark == null)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            stageMark.Delete();

            await _updateStageMarkCommand.ExecuteAsync(stageMark);
        }
    }
}
