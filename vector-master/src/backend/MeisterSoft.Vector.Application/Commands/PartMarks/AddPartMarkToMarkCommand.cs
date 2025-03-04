using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.PartMarks
{
    public class AddPartMarkToMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public AddPartMarkToMarkCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<PartMarkModel> ExecuteAsync(Guid markId)
        {
            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.PartMarks)}",
                $"{nameof(Mark.TemplateTasks)}",
                $"{nameof(Mark.Folder)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            var partMark = ((IMark)mark).AddPartMarkToEnd();

            await _updateCommand.ExecuteAsync(mark);

            return new PartMarkModel(partMark);
        }
    }
}
