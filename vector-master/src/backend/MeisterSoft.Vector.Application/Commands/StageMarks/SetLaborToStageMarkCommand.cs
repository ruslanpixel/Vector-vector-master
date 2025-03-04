using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMarks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.StageMarks
{
    public sealed class SetLaborToStageMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly StageMarksService _stageMarksService;
        private readonly IUpdateCommand _updateCommand;

        public SetLaborToStageMarkCommand(IGetByIdQuery getByIdQuery,
            StageMarksService stageMarksService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _stageMarksService = stageMarksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid stageMarkId, StageMarkLaborModel setLaborModel)
        {
            var labor = setLaborModel.Labor;

            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId);

            if (stageMark == null)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            _stageMarksService.SetLabor(stageMark, labor);

            await _updateCommand.ExecuteAsync(stageMark);
        }
    }
}
