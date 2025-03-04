using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public sealed class SetFormulaIsEnabledToMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly MarksService _marksService;
        private readonly IUpdateCommand _updateCommand;

        public SetFormulaIsEnabledToMarkCommand(
            IGetByIdQuery getByIdQuery,
            MarksService marksService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _marksService = marksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markId, IsFormulaEnabledModel isFormulaEnabledModel)
        {
            var isEnabled = isFormulaEnabledModel.IsEnabled;

            var mark = await _getByIdQuery.ExecuteAsync<Mark>(markId);

            if (mark == null || mark.IsDeleted)
                throw new EntityNotFoundException<Mark>(markId);

            _marksService.SetIsEnabledToFormula(mark, isEnabled);

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
