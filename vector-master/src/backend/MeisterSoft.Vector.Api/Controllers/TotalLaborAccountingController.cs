using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Application.TotalLaborAccounting.Queries;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TotalLaborAccountingController : Controller
    {
        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("chart")]
        public async Task<ActionResult<TotalLaborAccountingChartItemModel[]>> GetChart(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromQuery] bool isOnlyByPeriod,
            [FromServices] GetTotalLaborAccountingChartQuery getTotalLaborAccountingChartQuery)
        {
            return await getTotalLaborAccountingChartQuery.ExecuteAsync(datePeriodQueryModel, isOnlyByPeriod);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects")]
        public async Task<ActionResult<TotalLaborAccountingProjectModel[]>> GetProjects(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromQuery] bool isOnlyByPeriod,
            [FromServices] GetTotalLaborAccountingProjectsQuery getTotalLaborAccountingProjectsQuery)
        {
            return await getTotalLaborAccountingProjectsQuery.ExecuteAsync(datePeriodQueryModel, isOnlyByPeriod);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/excel-report")]
        public async Task<IActionResult> GetProjectsExcelReport(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromQuery] bool isOnlyByPeriod,
            [FromServices] GetTotalLaborAccountingProjectsExcelReportQuery
                getTotalLaborAccountingProjectsExcelReportQuery)
        {
            (string fileName, Stream stream) = await getTotalLaborAccountingProjectsExcelReportQuery.ExecuteAsync(
                datePeriodQueryModel, isOnlyByPeriod);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams")]
        public async Task<ActionResult<TotalLaborAccountingTeamModel[]>> GetTeamsByProject(
            [FromRoute] Guid projectId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingTeamsByProjectQuery getTotalLaborAccountingTeamsByProjectQuery)
        {
            return await getTotalLaborAccountingTeamsByProjectQuery.ExecuteAsync(projectId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams/excel-report")]
        public async Task<ActionResult<TotalLaborAccountingTeamModel[]>> GetTeamsByProjectExcelReport(
            [FromRoute] Guid projectId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingTeamsByProjectExcelReportQuery
                getTotalLaborAccountingTeamsByProjectExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getTotalLaborAccountingTeamsByProjectExcelReportQuery.ExecuteAsync(projectId,
                datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/chart")]
        public async Task<ActionResult<TotalLaborAccountingChartItemModel[]>> GetByProjectChart(
            [FromRoute] Guid projectId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingByProjectChartQuery
                getTotalLaborAccountingByProjectChartQuery)
        {
            return await getTotalLaborAccountingByProjectChartQuery.ExecuteAsync(projectId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams/{teamId}/users")]
        public async Task<ActionResult<TotalLaborAccountingUserModel[]>> GetUsersByProjectAndTeam(
            [FromRoute] Guid projectId,
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingUsersByProjectAndTeamQuery
                getTotalLaborAccountingUsersByProjectAndTeamQuery)
        {
            return await getTotalLaborAccountingUsersByProjectAndTeamQuery.ExecuteAsync(projectId, teamId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams/{teamId}/users/excel-report")]
        public async Task<IActionResult> GetUsersByProjectAndTeamExcelReport(
            [FromRoute] Guid projectId,
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery
                getTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery.ExecuteAsync(projectId, teamId, datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams/{teamId}/users/{userId}/tasks")]
        public async Task<ActionResult<TotalLaborAccountingTaskModel[]>> GetTasksByProjectAndTeamAndUser(
            [FromRoute] Guid projectId,
            [FromRoute] Guid userId,
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery
                getTotalLaborAccountingTasksByProjectAndTeamAndUserQuery)
        {
            return await getTotalLaborAccountingTasksByProjectAndTeamAndUserQuery.ExecuteAsync(
                projectId, userId, teamId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("projects/{projectId}/teams/{teamId}/users/{userId}/tasks/excel-report")]
        public async Task<IActionResult> GetTasksByProjectAndTeamAndUserExcelReport(
           [FromRoute] Guid projectId,
           [FromRoute] Guid userId,
           [FromRoute] Guid teamId,
           [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
           [FromServices] GetTasksByProjectAndTeamAndUserExcelReportQuery
                getTasksByProjectAndTeamAndUserExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getTasksByProjectAndTeamAndUserExcelReportQuery.ExecuteAsync(
                    projectId, userId, teamId, datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams")]
        public async Task<ActionResult<TotalLaborAccountingTeamModel[]>> GetTeams(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTeamsQuery getTeamsQuery)
        {
            return await getTeamsQuery.ExecuteAsync(datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/excel-report")]
        public async Task<IActionResult> GetTeamsExcelReport(
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetTeamsExcelReportQuery getTeamsExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getTeamsExcelReportQuery.ExecuteAsync(datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/{teamId}/users")]
        public async Task<ActionResult<TotalLaborAccountingUserModel[]>> GetUsersByTeam(
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetUsersByTeamQuery getUsersByTeamQuery)
        {
            return await getUsersByTeamQuery.ExecuteAsync(teamId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/{teamId}/users/excel-report")]
        public async Task<IActionResult> GetUsersByTeamExcelReport(
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetUsersByTeamExcelReportQuery getUsersByTeamExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getUsersByTeamExcelReportQuery.ExecuteAsync(teamId, datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/{teamId}/chart")]
        public async Task<ActionResult<TotalLaborAccountingChartItemModel[]>> GetByTeamChart(
            [FromRoute] Guid teamId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetByTeamChartQuery getByTeamChartQuery)
        {
            return await getByTeamChartQuery.ExecuteAsync(teamId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/{teamId}/users/{userId}/projects")]
        public async Task<ActionResult<TotalLaborAccountingProjectModel[]>> GetProjectsByTeamAndUser(
            [FromRoute] Guid teamId,
            [FromRoute] Guid userId,
            [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
            [FromServices] GetProjectsByTeamAndUserQuery getProjectsByTeamAndUserQuery)
        {
            return await getProjectsByTeamAndUserQuery.ExecuteAsync(
                teamId, userId, datePeriodQueryModel);
        }

        [PermissionBasedAuthorize(nameof(TotalLaborAccounting))]
        [HttpGet("teams/{teamId}/users/{userId}/projects/excel-report")]
        public async Task<IActionResult> GetProjectsByTeamAndUserExcelReport(
           [FromRoute] Guid teamId,
           [FromRoute] Guid userId,
           [Required] [FromQuery] DatePeriodQueryModel datePeriodQueryModel,
           [FromServices] GetProjectsByTeamAndUserExcelReportQuery getProjectsByTeamAndUserExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getProjectsByTeamAndUserExcelReportQuery.ExecuteAsync(
                teamId, userId, datePeriodQueryModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }
    }
}