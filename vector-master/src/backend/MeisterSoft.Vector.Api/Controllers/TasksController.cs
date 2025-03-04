using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Commands.Tasks;
using MeisterSoft.Vector.Application.Commands.UserTasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Queries.Iterations;
using MeisterSoft.Vector.Application.Queries.Tasks;
using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;
using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        [PermissionBasedAuthorize(Tasks.Read)]
        [HttpGet("{taskId}/detail")]
        [ProducesResponseType(200, Type = typeof(TaskDetailModel))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<TaskDetailModel>> GetTaskDetail([FromRoute] Guid taskId,
            [FromServices] GetTaskDetailQuery getTaskDetailQuery)
        {
            return await getTaskDetailQuery.ExecuteAsync(taskId);
        }

        [PermissionBasedAuthorize(Tasks.Read)]
        [HttpGet("{markTaskId}/history")]
        [ProducesResponseType(200, Type = typeof(TaskHistoryItemModel[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<TaskHistoryItemModel[]>> GetTaskHistory([FromRoute] Guid markTaskId,
            [FromServices] GetTaskHistoryQuery getTaskHistoryQuery)
        {
            return await getTaskHistoryQuery.ExecuteAsync(markTaskId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Tasks.Edit)]
        [HttpPut("{taskId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid taskId, [FromBody] UpdateTaskModel taskModel,
            [FromServices] UpdateTaskCommand updateTaskCommand)
        {
            await updateTaskCommand.ExecuteAsync(taskId, taskModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Tasks.Edit)]
        [HttpDelete("{taskId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Delete([FromRoute] Guid taskId,
            [FromServices] DeleteTaskCommand deleteTaskCommand)
        {
            await deleteTaskCommand.ExecuteAsync(taskId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Tasks.Read)]
        [HttpGet("{taskId}/iterations")]
        [ProducesResponseType(200, Type = typeof(IterationListModel[]))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IterationListModel[]>> GetIterations([FromRoute] Guid taskId,
            [FromServices] GetIterationsByTaskQuery getIterationsByTaskQuery)
        {
            return await getIterationsByTaskQuery.ExecuteAsync(taskId);
        }

        [PermissionBasedAuthorize(TaskDates.Read)]
        [HttpGet("{markTaskId}/dates")]
        [ProducesResponseType(200, Type = typeof(TaskDatesModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<TaskDatesModel>> GetDates([FromRoute] Guid markTaskId,
            [FromServices] GetDatesByTaskQuery getDatesByTaskQuery,
            [FromQuery] Guid? userTaskId = null)
        {
            return await getDatesByTaskQuery.ExecuteAsync(markTaskId, userTaskId);
        }
    }
}
