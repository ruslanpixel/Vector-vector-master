using MeisterSoft.Vector.Application.LaborAccounting;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaborAccountingController : ControllerBase
    {
        [PermissionBasedAuthorize(LaborAccounting.ReadOnlyMine)]
        [HttpPost("tasks")]
        public async Task<ActionResult<TaskCardsListModel>> GetTaskCards(
            [FromBody] GetTaskCardsFiltersModel getTaskCardsFiltersModel,
            [FromServices] GetTaskCardsQuery getTaskCardsQuery)
        {
            return await getTaskCardsQuery.ExecuteAsync(getTaskCardsFiltersModel);
        }

        [PermissionBasedAuthorize(LaborAccounting.ReadOnlyMine)]
        [HttpGet("tasks/info")]
        public async Task<ActionResult<TaskCardInfoModel>> GetTaskCardInfo(
            [Required] [FromQuery] GetTaskCardInfoQueryModel getTaskCardInfoQueryModel,
            [FromServices] GetTaskCardInfoQuery getTaskCardInfoQuery)
        {
            return await getTaskCardInfoQuery.ExecuteAsync(getTaskCardInfoQueryModel);
        }
    }
}
