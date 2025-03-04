using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Commands.Auth;
using MeisterSoft.Vector.Application.Queries.Auth;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(200, Type = typeof(TokensModel))]
        [ProducesResponseType(401)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<TokensModel>> Login([FromBody] LoginModel loginModel,
            [FromServices] LoginCommand loginCommand)
        {
            return await loginCommand.ExecuteAsync(loginModel);
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Logout([FromBody] string refreshToken,
            [FromServices] LogoutCommand logoutCommand)
        {
            await logoutCommand.ExecuteAsync(refreshToken);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("refreshToken")]
        [ProducesResponseType(200, Type = typeof(TokensModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<TokensModel>> RefreshToken([FromBody] string refreshToken,
            [FromServices] RefreshTokenCommand refreshTokenCommand)
        {
            return await refreshTokenCommand.ExecuteAsync(refreshToken);
        }

        [Authorize]
        [HttpGet("authenticated")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> IsAuthenticated(
            [FromServices] IsAuthenticatedQuery isAuthenticatedQuery)
        {
            await isAuthenticatedQuery.ExecuteAsync();

            return NoContent();
        }

        [Authorize]
        [HttpGet("current-user")]
        [ProducesResponseType(200, Type = typeof(CurrentUserModel))]
        public async Task<ActionResult<CurrentUserModel>> CurrentUser(
            [FromServices] GetCurrentUserQuery getCurrentUserQuery)
        {
            return await getCurrentUserQuery.ExecuteAsync();
        }

        [AllowAnonymous]
        [HttpGet("providers")]
        [ProducesResponseType(200, Type = typeof(ProviderModel[]))]
        public async Task<ActionResult<ProviderModel[]>> GetProviders(
            [FromServices] GetProvidersQuery getProvidersQuery)
        {
            return await getProvidersQuery.ExecuteAsync();
        }
    }
}
