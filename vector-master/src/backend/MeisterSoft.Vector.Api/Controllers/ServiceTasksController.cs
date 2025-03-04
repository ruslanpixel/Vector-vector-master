using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.ServiceTasks;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Queries.ServiceTasks;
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
    public class ServiceTasksController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ServiceTaskGetModel[]))]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<ServiceTaskGetModel[]>> GetAll(
            [FromServices] GetAllServiceTasksQuery getAllServiceTasks)
        {
            return await getAllServiceTasks.ExecuteAsync();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(ServiceTasks.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ServiceTaskGetModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Create([FromBody] ServiceTaskPostModel serviceTaskModel,
           [FromServices] CreateServiceTaskCommand createServiceTask)
        {
            ServiceTaskGetModel task = await createServiceTask.ExecuteAsync(serviceTaskModel);

            return CreatedAtAction(nameof(GetById), new { serviceTaskId = task.Id }, task);
        }

        [Authorize]
        [HttpGet("{serviceTaskId}")]
        [ProducesResponseType(200, Type = typeof(ServiceTaskGetModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceTaskGetModel>> GetById([FromRoute] Guid serviceTaskId,
           [FromServices] GetOneServiceTaskByIdQuery getOneServiceTaskById)
        {
            return await getOneServiceTaskById.ExecuteAsync(serviceTaskId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(ServiceTasks.Edit)]
        [HttpPut("{serviceTaskId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid serviceTaskId,
            [FromBody] ServiceTaskPutModel serviceTaskModel,
            [FromServices] UpdateServiceTaskCommand updateServiceTask)
        {
            await updateServiceTask.ExecuteAsync(serviceTaskId, serviceTaskModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(ServiceTasks.Edit)]
        [HttpDelete("{serviceTaskId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Delete([FromRoute] Guid serviceTaskId,
            [FromServices] DeleteServiceTaskCommand deleteServiceTask)
        {
            await deleteServiceTask.ExecuteAsync(serviceTaskId);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(TimeFund.Edit)]
        [HttpPost("time")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetServiceTaskTime(
            [FromBody] SetServiceTaskTimeModel setServiceTaskTimeModel,
            [FromServices] SetServiceTaskTimeCommand setServiceTaskTimeCommand)
        {
            await setServiceTaskTimeCommand.ExecuteAsync(setServiceTaskTimeModel);

            return NoContent();
        }

        [LicenseRequired]
        [Authorize]
        [HttpPost("available-time")]
        [ProducesResponseType(200, Type = typeof(KeyValuePair<DateTime, int>[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<KeyValuePair<DateTime, int>[]>> GetAvailableServiceTaskTime(
            [Required] [FromBody] AvailableTimeRequestModel availableTimeRequestModel,
            [FromServices] GetAvailableServiceTaskTimeQuery getAvailableServiceTaskTimeQuery)
        {
            return await getAvailableServiceTaskTimeQuery.ExecuteAsync(availableTimeRequestModel);
        }
    }
}
