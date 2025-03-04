using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MeisterSoft.Vector.Application.Models.Users;
using MeisterSoft.Vector.Application.Queries.Users;
using Microsoft.AspNetCore.Authorization;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ShortUserModel[]>> GetAllUsers(
            [FromServices] GetAllShortUsersQuery getAllShortUsersQuery)
        {
            return await getAllShortUsersQuery.ExecuteAsync();
        }
    }
}
