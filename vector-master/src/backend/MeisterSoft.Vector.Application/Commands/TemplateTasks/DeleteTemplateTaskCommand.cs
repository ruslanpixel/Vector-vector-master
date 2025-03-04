using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.TemplateTasks
{
    public class DeleteTemplateTaskCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteTemplateTaskCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid templateTaskId)
        {
            var templateTask = await _getByIdQuery.ExecuteAsync<TemplateTask>(templateTaskId);

            if (templateTask == null)
                throw new EntityNotFoundException<TemplateTask>(templateTaskId);

            templateTask.Delete();

            await _updateCommand.ExecuteAsync(templateTask);
        }
    }
}
