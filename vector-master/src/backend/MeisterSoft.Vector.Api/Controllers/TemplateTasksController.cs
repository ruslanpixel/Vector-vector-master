using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.TemplateTasks;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Application.Queries.TemplateTasks;
using Microsoft.AspNetCore.Mvc;

using static MeisterSoft.Vector.Api.Permissions;
 
namespace MeisterSoft.Vector.Api.Controllers
{
    //todo: добавить тесты
    [Route("api/[controller]")]
    [ApiController]
    public class TemplateTasksController : ControllerBase
    {
        [PermissionBasedAuthorize(MarkTemplateTasks.Read)]
        [HttpGet("{templateTaskId}")]
        public async Task<ActionResult<TemplateTaskModel>> GetById([FromRoute] Guid templateTaskId,
            [FromServices] GetTemplateTaskIdByIdQuery getTemplateTaskIdByIdQuery)
        {
            return await getTemplateTaskIdByIdQuery.ExecuteAsync(templateTaskId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkTemplateTasks.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(TemplateTaskModel))]
        public async Task<ActionResult<TemplateTaskModel>> Create(
            [FromBody] CreateTemplateTaskModel createTemplateTaskModel,
            [FromServices] CreateTemplateTaskCommand createTemplateTaskCommand)
        {
            var templateTask = await createTemplateTaskCommand.ExecuteAsync(createTemplateTaskModel);

            return CreatedAtAction(nameof(GetById), new { templateTaskId = templateTask.Id }, templateTask);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkTemplateTasks.Edit)]
        [HttpPut("{templateTaskId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Update([FromRoute] Guid templateTaskId, 
            [FromBody] UpdateTemplateTaskModel updateTemplateTaskModel,
            [FromServices] UpdateTemplateTaskCommand updateTemplateTaskCommand)
        {
            await updateTemplateTaskCommand.ExecuteAsync(templateTaskId, updateTemplateTaskModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkTemplateTasks.Edit)]
        [HttpDelete("{templateTaskId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> Delete([FromRoute] Guid templateTaskId,
            [FromServices] DeleteTemplateTaskCommand deleteTemplateTaskCommand)
        {
            await deleteTemplateTaskCommand.ExecuteAsync(templateTaskId);

            return NoContent();
        }
    }
}
