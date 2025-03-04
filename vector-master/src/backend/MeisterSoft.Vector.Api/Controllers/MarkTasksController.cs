using MeisterSoft.Vector.Application.Commands.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;

using static MeisterSoft.Vector.Domain.VectorRole;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarkTasksController : ControllerBase
    {
        //todo: написать тесты
        //todo: перенести в TasksController
        [LicenseRequired]
        [PermissionBasedAuthorize(Tasks.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(TaskModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<TaskModel>> Create([FromBody] CreateMarkTaskModel createMarkTaskModel,
            [FromServices] CreateMarkTaskCommand createMarkTaskCommand)
        {
            var taskModel = await createMarkTaskCommand.ExecuteAsync(createMarkTaskModel);

            return CreatedAtAction(nameof(TasksController.GetTaskDetail),
                nameof(TasksController).Replace("Controller", string.Empty),  //todo: убрать!
                new { taskId = taskModel.Id }, taskModel);
        }
    }
}
