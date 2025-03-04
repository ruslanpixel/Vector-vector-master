using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.MarkParameters;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Queries.MarkParameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;
 
namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarkParametersController : ControllerBase
    {
        [Authorize]
        [HttpGet("{markParameterId}")]
        public async Task<ActionResult<MarkParameterModel>> GetMarkParameterById([FromRoute] Guid markParameterId,
            [FromServices] GetMarkParameterByIdQuery getMarkParameterByIdQuery)
        {
            return await getMarkParameterByIdQuery.ExecuteAsync(markParameterId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(MarkParameterModel))]
        public async Task<ActionResult<MarkParameterModel>> Create(
            [FromBody] CreateMarkParameterModel createMarkParameterModel,
            [FromServices] CreateMarkParameterCommand createMarkParameterCommand)
        {
            var markParameter = await createMarkParameterCommand.ExecuteAsync(createMarkParameterModel);

            return CreatedAtAction(nameof(GetMarkParameterById), new { markParameterId = markParameter.Id },
                markParameter);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPut("{markParameterId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Update([FromRoute] Guid markParameterId,
            [FromBody] UpdateMarkParameterModel updateMarkParameterModel,
            [FromServices] UpdateMarkParameterCommand updateMarkParameterCommand,
            [FromQuery] bool resetValues = true)
        {
            await updateMarkParameterCommand.ExecuteAsync(markParameterId, updateMarkParameterModel, resetValues);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpDelete("{markParameterId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> Delete([FromRoute] Guid markParameterId,
            [FromServices] DeleteMarkParameterCommand deleteMarkParameterCommand)
        {
            await deleteMarkParameterCommand.ExecuteAsync(markParameterId);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPost("{markParameterId}/enabled")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> SetEnabled([FromRoute] Guid markParameterId,
            [FromBody] SetEnabledModel setEnabledModel,
            [FromServices] SetEnabledToMarkParameterCommand setEnabledToMarkParameterCommand)
        {
            await setEnabledToMarkParameterCommand.ExecuteAsync(markParameterId, setEnabledModel);

            return NoContent();
        }
    }
}