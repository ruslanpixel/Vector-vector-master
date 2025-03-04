using MeisterSoft.Vector.Application.Commands.Roles;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Roles;
using MeisterSoft.Vector.Application.Queries.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(RoleModel[]))]
        public async Task<ActionResult<RoleModel[]>> GetRoles(
            [FromServices] GetAllRolesQuery getAllRolesQuery)
        {
            return await getAllRolesQuery.ExecuteAsync();
        }

        [PermissionBasedAuthorize(Roles.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(RoleModel))]
        public async Task<ActionResult<RoleModel>> CreateRole(
            [FromBody] CreateRoleModel createRoleModel,
            [FromServices] CreateRoleCommand createRoleCommand)
        {
            return await createRoleCommand.ExecuteAsync(createRoleModel);
        }

        [PermissionBasedAuthorize(Roles.Edit)]
        [HttpPut("{roleId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> UpdateRole([FromRoute] Guid roleId,
            [FromBody] UpdateRoleModel updateRoleModel,
            [FromServices] UpdateRoleCommand updateRoleCommand)
        {
            await updateRoleCommand.ExecuteAsync(roleId, updateRoleModel);

            return NoContent();
        }

        [PermissionBasedAuthorize(Roles.Edit)]
        [HttpDelete("{roleId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> DeleteRole([FromRoute] Guid roleId,
            [FromServices] DeleteRoleCommand deleteRoleCommand)
        {
            await deleteRoleCommand.ExecuteAsync(roleId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Users.Edit)]
        [HttpPost("{roleId}/assign-user/{userId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(302)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> AssignRoleToUser([FromRoute] Guid roleId, [FromRoute] Guid userId,
            [FromServices] AssignRoleToUserCommand assignRoleToUserCommand)
        {
            await assignRoleToUserCommand.ExecuteAsync(roleId, userId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Users.Edit)]
        [HttpPost("{roleId}/unassign-user/{userId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(302)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> UnassignRoleFromUser([FromRoute] Guid roleId, [FromRoute] Guid userId,
            [FromServices] UnassignRoleFromUserCommand unassignRoleFromUserCommand)
        {
            await unassignRoleFromUserCommand.ExecuteAsync(roleId, userId);

            return NoContent();
        }
    }
}
