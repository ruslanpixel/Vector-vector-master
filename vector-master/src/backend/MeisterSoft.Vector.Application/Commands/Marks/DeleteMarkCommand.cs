using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class DeleteMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteMarkCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markId)
        {
            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.StageMarks)}",
                $"{nameof(Mark.TemplateTasks)}",
                $"{nameof(Mark.MarkTeamRelations)}",
                $"{nameof(Mark.MarkParameters)}",
                $"{nameof(Mark.PartMarks)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            ((IMark)mark).Delete();

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
