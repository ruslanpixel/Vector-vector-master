using MeisterSoft.Vector.Api;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.The1c.Api.Commands;
using MeisterSoft.Vector.The1c.Api.Models;
using MeisterSoft.Vector.The1c.Api.Queries;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.The1c.Api.Controllers
{
    [Route("api/1c")]
    [ApiController]
    public class The1CController : Controller
    {
        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Edit)]
        [HttpPost("zup-settings")]
        public async Task<IActionResult> SetZupSettings([FromBody] ZupSettingsModel zupSettingsModel,
            [FromServices] SetZupSettingsCommand setZupSettingsCommand)
        {
            await setZupSettingsCommand.ExecuteAsync(zupSettingsModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Read)]
        [HttpGet("zup-settings")]
        public async Task<ActionResult<ZupSettingsModel>> GetZupSettings(
            [FromServices] GetZupSettingsQuery getZupSettingsQuery)
        {
            return await getZupSettingsQuery.ExecuteAsync();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Edit)]
        [HttpPost("time-settings")]
        public async Task<IActionResult> SetTimeSettings([Required] [FromBody] TimeSettingsModel timeSettingsModel,
            [FromServices] SetTimeSettingsCommand setTimeSettingsCommand)
        {
            await setTimeSettingsCommand.ExecuteAsync(timeSettingsModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Read)]
        [HttpGet("time-settings")]
        public async Task<ActionResult<TimeSettingsModel>> GetTimeSettings(
            [FromServices] GetTimeSettingsQuery getTimeSettingsQuery)
        {
            return await getTimeSettingsQuery.ExecuteAsync();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Edit)]
        [HttpPost("test")]
        public async Task<ActionResult<TestConnectionResultModel>> TestConnection(
            [FromBody] ZupSettingsModel zupSettingsModel,
            [FromServices] TestConnectionCommand testConnectionCommand)
        {
            return await testConnectionCommand.ExecuteAsync(zupSettingsModel);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Edit)]
        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize([FromServices] SynchronizeCommand synchronizeCommand)
        {
            await synchronizeCommand.ExecuteAsync();

            return Accepted();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(The1cSettings.Read)]
        [HttpGet("synchronization-status")]
        public async Task<ActionResult<SynchronizationStatusModel>> GetSynchronizationStatus(
            [FromServices] GetSynchronizationStatusQuery getSynchronizationStatusQuery)
        {
            return await getSynchronizationStatusQuery.ExecuteAsync();
        }
    }
}
