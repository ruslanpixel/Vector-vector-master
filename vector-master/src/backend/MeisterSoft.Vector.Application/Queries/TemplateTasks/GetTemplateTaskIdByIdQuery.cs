using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.TemplateTasks
{
    public class GetTemplateTaskIdByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetTemplateTaskIdByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<TemplateTaskModel> ExecuteAsync(Guid templateTaskId)
        {
            var templateTask = await _getByIdQuery.ExecuteAsync<TemplateTask>(templateTaskId);

            if (templateTask == null)
                throw new EntityNotFoundException<TemplateTask>(templateTaskId);

            return new TemplateTaskModel(templateTask);
        }
    }
}
