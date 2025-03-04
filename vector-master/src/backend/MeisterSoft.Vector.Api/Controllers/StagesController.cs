using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Commands.StageMarks;
using MeisterSoft.Vector.Application.Commands.Stages;
using MeisterSoft.Vector.Application.Dto;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.WorkingGroupByMarks.Models;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Application.Queries.Stages;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks.Models;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByTeams;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByTeams.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StagesController : ControllerBase
    {
        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{stageId}")]
        [ProducesResponseType(200, Type = typeof(StageModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<StageModel>> GetById([FromRoute] Guid stageId,
            [FromServices] GetStageByIdQuery getStageByIdQuery)
        {
            return await getStageByIdQuery.ExecuteAsync(stageId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(StageModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Create([FromQuery] Guid projectId, [FromBody] CreateStageModel stageModel,
            [FromServices] CreateStageCommand createStageCommand,
            [FromQuery] Guid? parentStageId = null)
        {
            StageModel createdStageModel =
                await createStageCommand.ExecuteAsync(projectId, stageModel, parentStageId);

            return CreatedAtAction(nameof(GetById), new { stageId = createdStageModel.Id }, createdStageModel);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPut("{stageId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid stageId, [FromBody] UpdateStageModel stageModel,
            [FromServices] UpdateStageCommand updateStageCommand)
        {
            await updateStageCommand.ExecuteAsync(stageId, stageModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpDelete("{stageId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Delete([FromRoute] Guid stageId,
            [FromServices] DeleteStageCommand deleteStageCommand)
        {
            await deleteStageCommand.ExecuteAsync(stageId);

            return NoContent();
        }

        [PermissionBasedAuthorize(StageDocuments.Read)]
        [Pagination]
        [HttpGet("{stageId}/documents")]
        [ProducesResponseType(200, Type = typeof(DocumentInfoModel[]))]
        public async Task<ActionResult<DocumentInfoModel[]>> GetDocuments([FromRoute] Guid stageId,
            [FromServices] GetDocumentsByStageQuery getDocumentsByStageQuery)
        {
            return await getDocumentsByStageQuery.ExecuteAsync(stageId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageDocuments.Edit)]
        [HttpPost("{stageId}/attach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> AttachDocuments([FromRoute] Guid stageId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] AttachDocumentsToStageCommand attachDocumentsToStageCommand)
        {
            await attachDocumentsToStageCommand.ExecuteAsync(stageId, documentIds);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageDocuments.Edit)]
        [HttpPost("{stageId}/detach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> DetachDocuments([FromRoute] Guid stageId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] DetachDocumentsFromStageCommand detachDocumentsFromStageCommand)
        {
            await detachDocumentsFromStageCommand.ExecuteAsync(stageId, documentIds);

            return NoContent();
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        [HttpGet("{stageId}/economic-data")]
        public async Task<ActionResult<StageEconomicData>> GetEconomicData([FromRoute] Guid stageId,
            [FromServices] GetEconomicDataByStageQuery getEconomicDataByStageQuery)
        {
            return await getEconomicDataByStageQuery.ExecuteAsync(stageId);
        }

        //todo: написать тест
        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{stageId}/working-group-by-marks")]
        [ProducesResponseType(200, Type = typeof(WorkingGroupByMarksModel[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<WorkingGroupByMarksModel[]>> GetWorkingGroupByMarks([FromRoute] Guid stageId,
            [FromServices] GetWorkingGroupByMarksQuery getWorkingGroupByMarksQuery)
        {
            return await getWorkingGroupByMarksQuery.ExecuteAsync(stageId);
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [HttpPost("{stageId}/working-group-by-marks/excel-report")]
        [ProducesResponseType(200, Type = typeof(WorkingGroupByMarksModel[]))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> GetWorkingGroupByMarksExcelReport(
           [FromRoute] Guid stageId,
            [FromBody] WorkingGroupFilterModel workingGroupFilterModel,
           [FromServices] GetWorkingGroupByMarksExcelReportQuery getWorkingGroupByMarksExcelReportQuery)
        {
            (string fileName, Stream stream) =
                await getWorkingGroupByMarksExcelReportQuery.ExecuteAsync(stageId, workingGroupFilterModel);
            Response.Headers.Add("Access-Control-Expose-Headers", " Content-Disposition");

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(StageMarks.Edit)]
        [HttpPost("{stageId}/marks")]
        [ProducesResponseType(200, Type = typeof(StageMarkModel[]))]
        [ProducesResponseType(204)]
        public async Task<ActionResult<StageMarkModel[]>> CreateManyStageMarks([FromRoute] Guid stageId,
            [FromBody] CreateMarkOnStageModel[] createMarksOnStageModels,
            [FromServices] CreateManyStageMarksOnStageCommand createManyStageMarksOnStageCommand)
        {
            return await createManyStageMarksOnStageCommand.ExecuteAsync(stageId, createMarksOnStageModels);
        }

        //todo: написать тест
        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{stageId}/working-group-by-teams")]
        [ProducesResponseType(200, Type = typeof(WorkingGroupByTeamsModel[]))]
        public async Task<ActionResult<WorkingGroupByTeamsModel[]>> GetWorkingGroupByTeams(
            [FromRoute] Guid stageId,
            [FromServices] GetWorkingGroupByTeamsQuery getWorkingGroupByTeamsQuery)
        {
            return await getWorkingGroupByTeamsQuery.ExecuteAsync(stageId);
        }
    }
}
