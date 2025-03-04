using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Application.Queries.PartMarks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartMarksController : ControllerBase
    {
        [Authorize]
        [HttpGet("{partMarkId}")]
        public async Task<ActionResult<PartMarkModel>> GetPartMarkById([FromRoute] Guid partMarkId,
           [FromServices] GetPartMarkByIdQuery getPartMarkByIdQuery)
        {
            return await getPartMarkByIdQuery.ExecuteAsync(partMarkId);
        }
    }
}
