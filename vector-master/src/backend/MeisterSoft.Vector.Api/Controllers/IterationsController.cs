using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Iterations;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Application.Queries.Iterations;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using MeisterSoft.Vector.Domain;

using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IterationsController : ControllerBase
    {
        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpGet("{iterationId}")]
        public async Task<ActionResult<IterationModel>> GetIterationById([FromRoute] Guid iterationId,
            [FromServices] GetIterationByIdQuery getIterationByIdQuery)
        {
            return await getIterationByIdQuery.ExecuteAsync(iterationId);
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpPost("{iterationId}/approving")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> SetApprovingStatus([FromRoute] Guid iterationId,
           [FromBody] IterationApprovingStatus approvingStatus,
           [FromServices] SetApprovingStatusToIterationCommand setApprovingStatusToIterationCommand)
        {
            await setApprovingStatusToIterationCommand.ExecuteAsync(iterationId, approvingStatus);

            return NoContent();
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpPost("{iterationId}/check-list-item")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> SetCheckListItem([FromRoute] Guid iterationId,
           [FromBody] SetCheckListItemModel setCheckListItemModel,
           [FromServices] SetCheckListItemCommand setCheckListItemCommand)
        {
            await setCheckListItemCommand.ExecuteAsync(iterationId, setCheckListItemModel);

            return NoContent();
        }
    }
}
