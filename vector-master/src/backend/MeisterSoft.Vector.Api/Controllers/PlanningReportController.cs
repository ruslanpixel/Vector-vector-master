using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.Planning;
using Microsoft.AspNetCore.Mvc;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanningReportController : ControllerBase
    {
        [PermissionBasedAuthorize(PlanningActualReport.Read)]
        [HttpGet("legend")]
        public async Task<ActionResult<PlanningReportLegendModel[]>> GetLegend(
            [FromServices] GetPlanningReportLegendQuery getPlanningReportLegendQuery)
        {
            return await getPlanningReportLegendQuery.ExecuteAsync();
        }

        [PermissionBasedAuthorize(PlanningActualReport.Read)]
        [HttpGet("data")]
        public async Task<ActionResult<PlanningReportDataModel[]>> GetData(
            [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetPlanningReportDataQuery getPlanningReportDataQuery)
        {
            return await getPlanningReportDataQuery.ExecuteAsync(datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(PlanningActualReport.Read)]
        [HttpPost("excel-report")]
        public async Task<IActionResult> GetExcelReport(
            [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromBody] PlanningReportFilterModel planningReportFilterModel,
            [FromServices] GetPlanningReportExcelReportQuery getPlanningReportExcelReportQuery)
        {
            (string fileName, Stream stream) = 
                await getPlanningReportExcelReportQuery.ExecuteAsync(datePeriodQueryModel, planningReportFilterModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }
    }
}
