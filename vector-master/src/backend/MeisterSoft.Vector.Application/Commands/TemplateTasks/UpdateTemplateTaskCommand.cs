using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Commands.TemplateTasks
{
    public class UpdateTemplateTaskCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public UpdateTemplateTaskCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid templateTaskId, UpdateTemplateTaskModel updateTemplateTaskModel)
        {
            string name = updateTemplateTaskModel.Name;
            decimal completionPercentage = updateTemplateTaskModel.CompletionPercentage.GetValueOrDefault();
            decimal manHours = updateTemplateTaskModel.ManHours.GetValueOrDefault();

            var templateTask = await _getByIdQuery.ExecuteAsync<TemplateTask>(templateTaskId);

            if (templateTask == null)
                throw new EntityNotFoundException<TemplateTask>(templateTaskId);

            templateTask.SetName(name);
            templateTask.SetCompletionPercentage(completionPercentage);
            templateTask.SetManHours(manHours);

            await _updateCommand.ExecuteAsync(templateTask);
        }
    }
}
