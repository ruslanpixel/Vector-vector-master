using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        [PermissionBasedAuthorize(GlobalReports.Read)]
        [HttpGet("actual-hours")]
        public async Task<IActionResult> GetActualHoursReport(
            [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetActualHoursReportQuery getActualHoursReportQuery)
        {
            (string fileName, Stream stream) = await getActualHoursReportQuery.ExecuteAsync(datePeriodQueryModel);

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }
    }
}