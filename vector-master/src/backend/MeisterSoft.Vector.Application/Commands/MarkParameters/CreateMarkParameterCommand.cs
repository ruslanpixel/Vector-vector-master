using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.MarkParameters
{
    public sealed class CreateMarkParameterCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly MarksService _marksService;
        private readonly IUpdateCommand _updateCommand;

        public CreateMarkParameterCommand(
            IGetByIdQuery getByIdQuery,
            MarksService marksService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _marksService = marksService;
            _updateCommand = updateCommand;
        }

        public async Task<MarkParameterModel> ExecuteAsync(CreateMarkParameterModel createMarkParameterModel)
        {
            var markId = createMarkParameterModel.MarkId;

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId, ignoreQueryFilters: false,
                $"{nameof(Mark.MarkParameters)}");

            if (mark == null || mark.IsDeleted)
                throw new EntityNotFoundException<Mark>(markId);

            var markParameter = _marksService.AddParameter(mark, createMarkParameterModel,
                createMarkParameterModel.AvailableValues);

            await _updateCommand.ExecuteAsync(mark);

            return new MarkParameterModel(markParameter);
        }
    }
}
