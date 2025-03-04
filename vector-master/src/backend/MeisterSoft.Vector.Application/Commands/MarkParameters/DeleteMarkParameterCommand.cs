using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Services;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.MarkParameters
{
    public sealed class DeleteMarkParameterCommand
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IMarkParametersRepository _markParametersRepository;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly MarksService _marksService;
        private readonly IUpdateCommand _updateCommand;

        public DeleteMarkParameterCommand(
            IExistsQuery existsQuery,
            IMarkParametersRepository markParametersRepository,
            IGetByIdQuery getByIdQuery,
            MarksService marksService,
            IUpdateCommand updateCommand)
        {
            _existsQuery = existsQuery;
            _markParametersRepository = markParametersRepository;
            _getByIdQuery = getByIdQuery;
            _marksService = marksService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markParameterId)
        {
            if (await _existsQuery.ExecuteAsync<MarkParameter>(markParameterId) == false)
                throw new EntityNotFoundException<MarkParameter>(markParameterId);

            var markId = await _markParametersRepository.GetMarkIdByMarkParameterId(markParameterId);

            var mark = await _getByIdQuery.ExecuteAsync<Mark>(markId, ignoreQueryFilters: false,
                $"{nameof(Mark.MarkParameters)}");

            _marksService.DeleteMarkParameter(mark, markParameterId);

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
