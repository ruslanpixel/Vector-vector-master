using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.UserTasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Queries.UserTasks;
using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTasksController : ControllerBase
    {
        [Obsolete("Использовать SetMultiplePlannedTime")]
        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPlannedTime.EditOnlyMyTeams)]
        [HttpPost("planned-time")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetPlannedTime([FromBody] PlannedTimeModel plannedTimeModel,
            [FromServices] SetPlannedTimeCommand plannedTime)
        {
            await plannedTime.ExecuteAsync(plannedTimeModel);

            return NoContent();
        }

        //todo: написать тесты
        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPlannedTime.EditOnlyMyTeams)]
        [HttpPost("multiple-planned-time")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetMultiplePlannedTime([FromBody] MultipleTimeModel multipleTimeModel,
            [FromServices] SetMultiplePlannedTimeCommand setMultiplePlannedTimeCommand)
        {
            await setMultiplePlannedTimeCommand.ExecuteAsync(multipleTimeModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPlannedTime.EditOnlyMyTeams)]
        [HttpPost("available-planned-time")]
        [ProducesResponseType(200, Type = typeof(KeyValuePair<DateTime, int>[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<KeyValuePair<DateTime, int>[]>> GetAvailablePlannedTime(
            [Required] [FromBody] AvailableTimeRequestModel availableTimeRequestModel,
            [FromServices] GetAvailablePlannedTimeQuery getAvailablePlannedTimeQuery)
        {
            return await getAvailablePlannedTimeQuery.ExecuteAsync(availableTimeRequestModel);
        }

        [Obsolete("Использовать SetMultipleActualTime")]
        [LicenseRequired]
        [PermissionBasedAuthorize(TaskActualTime.EditOnlyMine)]
        [HttpPost("actual-time")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> SetActualTime([FromBody] ActualTimePostModel actualTimeModel,
           [FromServices] SetActualTimeCommand setActualTimeCommand)
        {
            await setActualTimeCommand.ExecuteAsync(actualTimeModel);

            return NoContent();
        }

        //todo: написать тесты
        [LicenseRequired]
        [PermissionBasedAuthorize(TaskActualTime.EditOnlyMine)]
        [HttpPost("multiple-actual-time")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetMultipleActualTime([FromBody] MultipleTimeModel multipleTimeModel,
            [FromServices] SetMultipleActualTimeCommand setMultipleActualTimeCommand)
        {
            await setMultipleActualTimeCommand.ExecuteAsync(multipleTimeModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskActualTime.EditOnlyMine)]
        [HttpGet("available-actual-time")]
        [ProducesResponseType(200, Type = typeof(int))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<int>> GetAvailableActualTime(
            [Required] [FromQuery] Guid userId,
            [Required] [FromQuery] DateTime date,
            [FromServices] GetAvailableActualTimeQuery getAvailableActualTimeQuery)
        {
            return await getAvailableActualTimeQuery.ExecuteAsync(userId, date);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskDateStatus.EditOnlyMyTeams)]
        [HttpPost("multiple-status")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetMultipleStatus([FromBody] MultipleStatusModel multipleStatusModel,
            [FromServices] SetMultipleStatusCommand setMultipleStatusCommand)
        {
            await setMultipleStatusCommand.ExecuteAsync(multipleStatusModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPerformer.Edit)]
        [HttpPost("attach-user")]
        [ProducesResponseType(200, Type = typeof(Guid))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<Guid>> AttachUser([FromBody] UserTaskTeamModel userTaskTeamModel,
            [FromServices] AttachUserToTaskCommand attachUserToTaskCommand)
        {
            return await attachUserToTaskCommand.ExecuteAsync(userTaskTeamModel);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPerformer.Edit)]
        [HttpPost("change-attached-user")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> ChangeAttachedUser([FromBody] UserTaskTeamModel userTaskTeamModel,
            [FromServices] ChangeAttachedUserToTaskCommand changeAttachedUserToTaskCommand)
        {
            await changeAttachedUserToTaskCommand.ExecuteAsync(userTaskTeamModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TaskPerformer.Edit)]
        [HttpPost("detach-user")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> DetachUser([FromBody] UserTaskModel userTaskModel,
            [FromServices] DetachUserFromTaskCommand detachUserFromTaskCommand)
        {
            await detachUserFromTaskCommand.ExecuteAsync(userTaskModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Permissions.TaskStatus.EditOnlyMine)]
        [HttpPost("status")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> ChangeUserTaskStatus(
            [FromBody] ChangeUserTaskStatusModel changeUserTaskStatusModel,
            [FromServices] ChangeUserTaskStatusCommand changeUserTaskStatusCommand)
        {
            await changeUserTaskStatusCommand.ExecuteAsync(changeUserTaskStatusModel);

            return NoContent();
        }

        // For only tests
        [Authorize]
        [HttpGet("status")]
        [ProducesResponseType(200, Type = typeof(UserTaskStatusModel))]
        public async Task<ActionResult<UserTaskStatusModel>> GetUserTaskStatus(
        [FromQuery] GetUserTaskStatusQueryModel getUserTaskStatusModel,
        [FromServices] GetUserTaskStatusQuery getUserTaskStatusQuery)
        {
            return await getUserTaskStatusQuery.ExecuteAsync(getUserTaskStatusModel);
        }
    }
}
