using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.StageMarks;
using MeisterSoft.Vector.Application.Models.StageMarks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Application.Queries.StageMarks;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StageMarksController : ControllerBase
    {
        [PermissionBasedAuthorize(StageMarks.Read)]
        [HttpGet("{stageMarkId}")]
        public async Task<ActionResult<StageMarkModel>> GetById([FromRoute] Guid stageMarkId,
            [FromServices] GetStageMaskByIdQuery getStageMaskByIdQuery)
        {
            return await getStageMaskByIdQuery.ExecuteAsync(stageMarkId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageMarks.Edit)]
        [HttpPut("{stageMarkId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> UpdateStageMark([FromRoute] Guid stageMarkId,
            [FromBody] UpdateStageMaskModel updateStageMarkModel,
            [FromServices] UpdateStageMarkCommand updateStageMarkCommand)
        {
            await updateStageMarkCommand.ExecuteAsync(stageMarkId, updateStageMarkModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageMarks.Edit)]
        [HttpPut("{stageMarkId}/labor")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> SetLabor([FromRoute] Guid stageMarkId,
            [FromBody] StageMarkLaborModel setLaborModel,
            [FromServices] SetLaborToStageMarkCommand setLaborToStageMarkCommand)
        {
            await setLaborToStageMarkCommand.ExecuteAsync(stageMarkId, setLaborModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageMarks.Edit)]
        [HttpDelete("{stageMarkId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Delete([FromRoute] Guid stageMarkId,
            [FromServices] DeleteStageMarkCommand deleteStageMarkCommand)
        {
            await deleteStageMarkCommand.ExecuteAsync(stageMarkId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Tasks.Read)]
        [HttpGet("{stageMarkId}/task-names")]
        public async Task<ActionResult<string[]>> GetAllTaskNames([FromRoute] Guid stageMarkId,
            [FromServices] GetAllTaskNamesQuery getAllTaskNamesQuery)
        {
            return await getAllTaskNamesQuery.ExecuteAsync(stageMarkId);
        }

        [PermissionBasedAuthorize(nameof(StageMarkStatus))]
        [LicenseRequired]
        [HttpPost("{stageMarkId}/status")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> SetStatus([FromRoute] Guid stageMarkId,
            [FromBody] SetStageMarkStatusModel setStageMarkStatusModel,
            [FromServices] SetStageMarkStatusCommand setStageMarkStatusCommand)
        {
            await setStageMarkStatusCommand.ExecuteAsync(stageMarkId, setStageMarkStatusModel);

            return NoContent();
        }

        [PermissionBasedAuthorize(StageMarkParameterValues.Edit)]
        [LicenseRequired]
        [HttpPut("{stageMarkId}/parameter-values")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> SetParameterValues([FromRoute] Guid stageMarkId,
            [FromBody] ParameterValuesModel parameterValuesModel,
            [FromServices] SetParameterValuesCommand setParameterValuesCommand)
        {
            await setParameterValuesCommand.ExecuteAsync(stageMarkId, parameterValuesModel);

            return NoContent();
        }

        [PermissionBasedAuthorize(StageMarkParameterValues.Read)]
        [LicenseRequired]
        [HttpGet("{stageMarkId}/parameter-values")]
        public async Task<ActionResult<ParameterValuesModel>> GetParameterValues([FromRoute] Guid stageMarkId,
            [FromServices] GetParameterValuesQuery getParameterValuesQuery)
        {
            return await getParameterValuesQuery.ExecuteAsync(stageMarkId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageMarkParameterValues.Edit)]
        [HttpPost("predict")]
        [ProducesResponseType(200, Type = typeof(PredictedLaborWithCheckModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<PredictedLaborWithCheckModel>> GetPredictLabor(
            [FromBody]  GetLaborPredictModel getLaborPredictModel,
            [FromServices] GetPredictLaborForStageMarkQuery getPredictLaborForStageMarkQuery)
        {
            return await getPredictLaborForStageMarkQuery.ExecuteAsync(getLaborPredictModel);
        }
    }
}
