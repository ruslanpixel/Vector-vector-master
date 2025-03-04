using MeisterSoft.Vector.Application.Commands.UserSettings;
using MeisterSoft.Vector.Application.Models.UserSettings;
using MeisterSoft.Vector.Application.Queries.UserSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserSettingsController : ControllerBase
    {
        [Authorize]
        [HttpPut("{userSettingKey}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> SetUserSetting(
            [FromRoute] string userSettingKey,
            [FromBody] UserSettingModel userSettingModel,
            [FromServices] SetUserSettingCommand setUserSettingCommand)
        {
            await setUserSettingCommand.ExecuteAsync(userSettingKey, userSettingModel);

            return NoContent();
        }

        [Authorize]
        [HttpGet("{userSettingKey}")]
        public async Task<ActionResult<UserSettingModel>> GetUserSetting(
            [FromRoute] string userSettingKey,
            [FromServices] GetUserSettingQuery getUserSettingQuery)
        {
            return await getUserSettingQuery.ExecuteAsync(userSettingKey);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<UserSettingModel[]>> GetAllUserSettings(
            [FromServices] GetAllUserSettingsQuery getAllUserSettingsQuery)
        {
            return await getAllUserSettingsQuery.ExecuteAsync();
        }
    }
}