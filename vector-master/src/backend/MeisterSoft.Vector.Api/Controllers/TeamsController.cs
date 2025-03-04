using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Commands.Teams;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Teams;
using MeisterSoft.Vector.Application.Queries.Teams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ShortTeamModel[]))]
        [ProducesResponseType(204)]
        public async Task<ActionResult<ShortTeamModel[]>> GetAllTeams(
            [FromServices] GetAllTeamsQuery getAllTeamsQuery)
        {
            return await getAllTeamsQuery.ExecuteAsync();
        }

        [Authorize]
        [HttpGet("{teamId}")]
        [ProducesResponseType(200, Type = typeof(TeamModel))]
        public async Task<ActionResult<TeamModel>> GetById([FromRoute] Guid teamId,
            [FromServices] GetTeamByIdQuery getTeamByIdQuery)
        {
            return await getTeamByIdQuery.ExecuteAsync(teamId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Teams.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(TeamModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<TeamModel>> Create([FromBody] CreateTeamModel teamModel,
            [FromServices] CreateTeamCommand createTeamCommand)
        {
            var team = await createTeamCommand.ExecuteAsync(teamModel);

            return CreatedAtAction(nameof(GetById), new { teamId = team.Id }, team);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Teams.Edit)]
        [HttpPut("{teamId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid teamId, [FromBody] UpdateTeamModel teamModel,
            [FromServices] UpdateTeamCommand updateTeamCommand)
        {
            await updateTeamCommand.ExecuteAsync(teamId, teamModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Teams.Edit)]
        [HttpPut("{teamId}/users")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> UpdateUsers([FromRoute] Guid teamId, [FromBody] IEnumerable<Guid> userIds,
             [FromServices] UpdateUsersInTeamCommand updateUsersInTeamCommand)
        {
            await updateUsersInTeamCommand.ExecuteAsync(teamId, userIds);

            return NoContent();
        }

        [Authorize]
        [HttpGet("{teamId}/users")]
        [ProducesResponseType(200, Type = typeof(Guid[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<Guid[]>> GetUsers([FromRoute] Guid teamId,
            [FromServices] GetUsersByTeamQuery getUsersByTeamQuery)
        {
            return await getUsersByTeamQuery.ExecuteAsync(teamId);
        }
    }
}
