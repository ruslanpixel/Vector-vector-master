using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<PermissionModel[]>> GetPermssions(
            [FromServices] GetPermissionsQuery getPermissionsQuery)
        {
            return await getPermissionsQuery.ExecuteAsync();
        }
    }
}