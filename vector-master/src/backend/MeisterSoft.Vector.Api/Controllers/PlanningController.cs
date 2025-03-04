using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Models.Planning.ServiceTasksByUser;
using MeisterSoft.Vector.Application.Models.Planning.TimeFund;
using MeisterSoft.Vector.Application.Queries.Planning;
using Microsoft.AspNetCore.Mvc;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanningController : ControllerBase
    {
        [PermissionBasedAuthorize(Planning.ReadOnlyMyTeams)]
        [HttpPost]
        public async Task<ActionResult<PlanningModel>> GetPlanning(
            [FromBody] PlannedFiltersModel plannedFiltersModel,
            [FromServices] GetPlanningQuery getPlanningQuery)
        {
            return await getPlanningQuery.ExecuteAsync(plannedFiltersModel);
        }

        [PermissionBasedAuthorize(Planning.ReadOnlyMyTeams)]
        [HttpPost("excel-report")]
        public async Task<IActionResult> GetPlanningExcelReport(
            [FromQuery] PlanningExcelReportMode mode,
            [FromBody] PlannedFiltersModel plannedFiltersModel,
            [FromServices] GetPlanningExcelReportQuery getPlanningExcelReportQuery)
        {
            (string fileName, Stream stream) = await getPlanningExcelReportQuery.ExecuteAsync(plannedFiltersModel, mode);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");
            
            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(Tasks.Read)]
        [HttpGet("available-users")]
        public async Task<ActionResult<TeamWithUsersTimeModel[]>> GetAvailableUsers(
            [Required] [FromQuery] Guid stageMarkId,
            [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetAvailableUsersQuery getAvailableUsersQuery)
        {
            return await getAvailableUsersQuery.ExecuteAsync(stageMarkId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(TimeFund.ReadOnlyMyTeams)]
        [HttpGet("time-fund")]
        public async Task<ActionResult<TimeFundModel>> GetTimeFund(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTimeFundQuery getTimeFundQuery)
        {
            return await getTimeFundQuery.ExecuteAsync(datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(TimeFund.ReadOnlyMyTeams)]
        [HttpGet("service-tasks")]
        public async Task<ActionResult<TimeFundServiceTasksModel>> GetServiceTasksByUser(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetServiceTasksByUserQuery getTimeFundServiceTasksQuery)
        {
            return await getTimeFundServiceTasksQuery.ExecuteAsync(datePeriodQueryModel);
        }
    }
}
