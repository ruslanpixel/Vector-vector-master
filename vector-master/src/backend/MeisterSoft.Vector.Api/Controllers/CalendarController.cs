using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Queries;

using static MeisterSoft.Vector.Api.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace MeisterSoft.Vector.Api.Controllers
{
    //todo: развести на назные контроллеры
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarController : ControllerBase
    {
        [Authorize]
        [HttpGet("scheme")]
        [ProducesResponseType(200, Type = typeof(CalendarSchemeModel))]
        public async Task<ActionResult<CalendarSchemeModel>> GetScheme(
            [FromServices] GetSchemeQuery getSchemeQuery)
        {
            return await getSchemeQuery.ExecuteAsync();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Calendar.Edit)]
        [HttpPost("scheme")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> SetScheme([FromBody] CalendarSchemeModel calendarSchemeModel,
            [FromServices] SetSchemeCommand setSchemeCommand)
        {
            await setSchemeCommand.ExecuteAsync(calendarSchemeModel);

            return NoContent();
        }

        [Authorize]
        [HttpGet("ex-special-dates")] //todo: убрать
        [HttpGet("special-dates")]
        [ProducesResponseType(200, Type = typeof(CalendarDayModel[]))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<CalendarDayModel[]>> GetAllSpecialDates(
            [FromServices] GetAllSpecialDatesQuery getAllSpecialDatesQuery)
        {
            return await getAllSpecialDatesQuery.ExecuteAsync();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Calendar.Edit)]
        [HttpPost("ex-special-dates")] //todo: убрать
        [HttpPost("special-dates")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> SetSpecialDate([FromBody] CalendarDayModel model,
            [FromServices] SetSpecialDateCommand setSpecialDateCommand)
        {
            await setSpecialDateCommand.ExecuteAsync(model);

            return NoContent();
        }
    }
}
