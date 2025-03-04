using MeisterSoft.Vector.Application.Commands.Settings;
using MeisterSoft.Vector.Application.Queries.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        [PermissionBasedAuthorize(VatSettings.Edit)]
        [HttpPut("vat")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> SetVat([FromBody] decimal vat, [FromServices] SetVatCommand setVatCommand)
        {
            await setVatCommand.ExecuteAsync(vat);

            return NoContent();
        }

        [Authorize]
        [HttpGet("vat")]
        [ProducesResponseType(200, Type = typeof(decimal))]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<decimal>> GetVat([FromServices] GetVatQuery getVatQuery)
        {
            return await getVatQuery.ExecuteAsync();
        }
    }
}