using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Commands.Mails;
using MeisterSoft.Vector.Application.Models.Emails;
using MeisterSoft.Vector.Application.Queries.Mails;
using Microsoft.AspNetCore.Mvc;

using static MeisterSoft.Vector.Api.Permissions;
 
namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailsController : ControllerBase
    {
        [PermissionBasedAuthorize(EmailServerSettings.Read)]
        [HttpGet("server-settings")]
        public async Task<ActionResult<EmailServerSettingsModel>> GetEmailServerSettings(
            [FromServices] GetEmailServerSettingsQuery getEmailServerSettingsQuery)
        {
            return await getEmailServerSettingsQuery.ExecuteAsync();
        }

        [PermissionBasedAuthorize(EmailServerSettings.Edit)]
        [HttpPut("server-settings")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> SetEmailServerSettings(
           [FromBody] EmailServerSettingsModel emailServerSettingsModel,
           [FromServices] SetEmailServerSettingsCommand setEmailServerSettingsCommand)
        {
            await setEmailServerSettingsCommand.ExecuteAsync(emailServerSettingsModel);

            return NoContent();
        }
    }
}