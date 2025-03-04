using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.PartMarks
{
    public class DeleteLastPartMarkToMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteLastPartMarkToMarkCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markId)
        {
            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.PartMarks)}.{nameof(Mark.StageMarks)}",
                $"{nameof(Mark.PartMarks)}.{nameof(Mark.TemplateTasks)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            ((IMark)mark).DeleteLastPartMark();

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
