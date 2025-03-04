using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.MarkParameters
{
    public sealed class UpdateMarkParameterCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly MarksService _marksService;
        private readonly IUpdateCommand _updateCommand;

        public UpdateMarkParameterCommand(
            IGetByIdQuery getByIdQuery,
            MarksService marksService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _marksService = marksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markParameterId, UpdateMarkParameterModel updateMarkParameterModel,
            bool resetValues)
        {
            var markId = updateMarkParameterModel.MarkId;

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId, ignoreQueryFilters: false,
                $"{nameof(Mark.MarkParameters)}");

            if (mark == null || mark.IsDeleted)
                throw new EntityNotFoundException<Mark>(markId);

            _marksService.UpdateParameter(mark, markParameterId, updateMarkParameterModel,
                updateMarkParameterModel.AvailableValues, resetValues);

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
