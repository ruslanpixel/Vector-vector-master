using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.TemplateTasksFileParsing;
using MeisterSoft.Vector.TemplateTasksFileParsing.Dtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Marks
{
    public class CreateTemplateTasksFromFileCommand
    {
        private readonly TemplateTasksFileParser _templateTasksFileParser;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateTemplateTasksFromFileCommand(
            TemplateTasksFileParser templateTasksFileParser,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _templateTasksFileParser = templateTasksFileParser;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<TemplateTaskModel[]> ExecuteAsync(Guid markId, IFormFile formFile)
        {
            //todo: проверять что ContentType == xls | xlsx и файл заканчивается на. и написать тесты

            //todo: добавить проверки на конкретные перм для РП

            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.TemplateTasks)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            IReadOnlyCollection<TemplateTasksItemDto> dtos;
            using (var stream = formFile.OpenReadStream())
            {
                dtos = _templateTasksFileParser.Parse(stream);
            }

            var templateTasksToCreate = new List<TemplateTask>();
            foreach (TemplateTasksItemDto item in dtos.OrderBy(k => k.Number))
            {
                var templateTask = new TemplateTask(mark.Id, mark, item.Title, item.CompletionPercentage,
                    item.ManHours);

                templateTasksToCreate.Add(templateTask);
            }

            mark.CreateTemplateTasksWithDeleledOldsAndReordering(templateTasksToCreate);

            await _updateCommand.ExecuteAsync(mark);

            return templateTasksToCreate
                .Select(tt => new TemplateTaskModel(tt))
                .ToArray();
        }
    }
}
