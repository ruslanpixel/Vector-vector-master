using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class SetOrderByMarkCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public SetOrderByMarkCommand(IGetByIdQuery getByIdQuery, IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid markId, IEnumerable<Guid> templateTaskIds)
        {
            //todo: добавить проверки на конкретные перм для РП

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId);

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            mark.SetTemplateTasksOrder(templateTaskIds);

            await _updateCommand.ExecuteAsync(mark);
        }
    }
}
