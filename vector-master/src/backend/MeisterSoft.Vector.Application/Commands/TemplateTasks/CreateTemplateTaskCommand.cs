using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.TemplateTasks
{
    public class CreateTemplateTaskCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateTemplateTaskCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<TemplateTaskModel> ExecuteAsync(CreateTemplateTaskModel createTemplateTaskModel)
        {
            Guid markId = createTemplateTaskModel.MarkId.GetValueOrDefault();
            string name = createTemplateTaskModel.Name;
            decimal completionPercentage = createTemplateTaskModel.CompletionPercentage.GetValueOrDefault();
            decimal manHours = createTemplateTaskModel.ManHours.GetValueOrDefault();

            var mark = await _getByIdQuery.ExecuteAsync<Mark>(markId, nameof(Mark.TemplateTasks));

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            TemplateTask templateTask = new TemplateTask(markId, mark, name, completionPercentage, manHours);

            mark.AddTemplateTask(templateTask);

            await _updateCommand.ExecuteAsync(mark);

            return new TemplateTaskModel(templateTask);
        }
    }
}
