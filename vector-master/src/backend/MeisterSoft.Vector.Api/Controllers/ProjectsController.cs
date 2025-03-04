using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Commands.Projects;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Application.Models.Stages;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Application.Queries.Projects;
using MeisterSoft.Vector.Application.Queries.Stages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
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
    public class ProjectsController : ControllerBase
    {
        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpGet("list")]
        [ProducesResponseType(200, Type = typeof(ProjectListModel[]))]
        public async Task<ActionResult<ProjectListModel[]>> GetAllList(
            [FromServices] GetAllProjectsListQuery getAllProjectsListQuery)
        {
            return await getAllProjectsListQuery.ExecuteAsync();
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpGet("{projectId}")]
        [ProducesResponseType(200, Type = typeof(ProjectGetModel))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<ProjectGetModel>> GetById([FromRoute] Guid projectId,
            [FromServices] GetProjectByIdQuery getProjectByIdQuery)
        {
            return await getProjectByIdQuery.ExecuteAsync(projectId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Projects.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ProjectGetModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Create([FromBody] ProjectPostModel projectModel,
            [FromServices] CreateProjectCommand createProjectCommand)
        {
            ProjectGetModel createdProjectModel = await createProjectCommand.ExecuteAsync(projectModel);

            return CreatedAtAction(nameof(GetById), new { projectId = createdProjectModel.Id }, createdProjectModel);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Projects.Edit)]
        [HttpPut("{projectId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid projectId, [FromBody] ProjectPutModel projectModel,
            [FromServices] UpdateProjectCommand updateProjectCommand)
        {
            await updateProjectCommand.ExecuteAsync(projectId, projectModel);

            return NoContent();
        }

        //todo: используется только для тестов
        [LicenseRequired]
        [PermissionBasedAuthorize(Projects.Edit)]
        [HttpPost("allowed-users")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetAllowedUsers(
            [FromBody] SetAllowedUsersForProjectModel setAllowedUsersForProjectModel,
            [FromServices] SetAllowedUsersForProjectCommand setAllowedUsersForProjectCommand)
        {
            await setAllowedUsersForProjectCommand.ExecuteAsync(setAllowedUsersForProjectModel);

            return NoContent();
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [Pagination]
        [HttpGet("{projectId}/documents")]
        [ProducesResponseType(200, Type = typeof(DocumentInfoModel[]))]
        public async Task<ActionResult<DocumentInfoModel[]>> GetDocuments([FromRoute] Guid projectId,
            [FromServices] GetDocumentsByProjectQuery getDocumentsByProjectQuery)
        {
            return await getDocumentsByProjectQuery.ExecuteAsync(projectId);
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [Pagination]
        [HttpGet("{projectId}/all-documents")]
        [ProducesResponseType(200, Type = typeof(DocumentWithRelationModel[]))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<DocumentWithRelationModel[]>> GetAllDocuments([FromRoute] Guid projectId,
            [FromServices] GetAllDocumentsByProjectQuery getAllDocumentsByProjectQuery)
        {
            return await getAllDocumentsByProjectQuery.ExecuteAsync(projectId);
        }

        //todo: на добавление/удаления проектов для ProjectManager только для своих проектов
        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpPost("{projectId}/attach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> AttachDocuments([FromRoute] Guid projectId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] AttachDocumentsToProjectCommand attachDocumentsToProjectCommand)
        {
            await attachDocumentsToProjectCommand.ExecuteAsync(projectId, documentIds);

            return NoContent();
        }

        //todo: на добавление/удаления проектов для ProjectManager только для своих проектов
        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpPost("{projectId}/detach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> DetachDocuments([FromRoute] Guid projectId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] DetachDocumentsFromProjectCommand detachDocumentsFromProjectCommand)
        {
            await detachDocumentsFromProjectCommand.ExecuteAsync(projectId, documentIds);

            return NoContent();
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpPost("{projectId}/soft-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> AttachSoftDocument([FromRoute] Guid projectId,
            [FromBody] IEnumerable<Guid> documentIds,
            [FromServices] AttachSoftDocumentsCommand attachSoftDocumentsCommand)
        {
            await attachSoftDocumentsCommand.ExecuteAsync(projectId, documentIds);

            return NoContent();
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpDelete("{projectId}/soft-documents/{documentId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> DeleteSoftDocument([FromRoute] Guid projectId, [FromRoute] Guid documentId,
            [FromServices] DeleteSoftDocumentCommand deleteSoftDocumentCommand)
        {
            await deleteSoftDocumentCommand.ExecuteAsync(projectId, documentId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{projectId}/stages-tree")]
        public async Task<ActionResult<StageExtendNoteModel[]>> GetStagesTree([FromRoute] Guid projectId,
            [FromQuery] bool withStageMarks,
            [FromServices] GetStagesTreeByProjectQuery getStagesTreeByProjectQuery)
        {
            return await getStagesTreeByProjectQuery.ExecuteAsync(projectId, withStageMarks);
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{projectId}/stage-indexes-tree")]
        public async Task<ActionResult<JToken>> GetStageIndexesTree([FromRoute] Guid projectId,
             [FromServices] GetStageIndexesTreeByProjectQuery getStageIndexesTreeByProjectQuery)
        {
            return await getStageIndexesTreeByProjectQuery.ExecuteAsync(projectId);
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        [HttpGet("{projectId}/economic-data")]
        public async Task<ActionResult<Application.Dto.ProjectEconomicData>> GetEconomicData([FromRoute] Guid projectId,
             [FromServices] GetEconomicDataByProjectQuery getEconomicDataByProjectQuery)
        {
            return await getEconomicDataByProjectQuery.ExecuteAsync(projectId);
        }

        [PermissionBasedAuthorize(ProjectAnalytics.Read)]
        [HttpGet("{projectId}/employee-hours")]
        public async Task<ActionResult<TotalEmployeeHoursModel[]>> GetEmployeeHours(
            [FromRoute] Guid projectId,
            [FromServices] GetTotalEmployeeHoursQuery getTotalEmployeeHoursQuery)
        {
            return await getTotalEmployeeHoursQuery.ExecuteAsync(projectId);
        }

        [PermissionBasedAuthorize(ProjectAnalytics.Read)]
        [HttpGet("{projectId}/total-balance")]
        public async Task<ActionResult<TotalBalanceModel>> GetTotalBalance([FromRoute] Guid projectId,
            [FromServices] GetTotalBalanceQuery getTotalBalanceQuery)
        {
            return await getTotalBalanceQuery.ExecuteAsync(projectId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Projects.Edit)]
        [HttpPut("{projectId}/image")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> SetImage([FromRoute] Guid projectId, [FromForm] IFormFile file,
            [FromServices] SetImageToProjectCommand setImageToProjectCommand)
        {
            await setImageToProjectCommand.ExecuteAsync(projectId, file);

            return NoContent();
        }

        [PermissionBasedAuthorize(nameof(Projects))]
        [HttpGet("{projectId}/image")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetImage([FromRoute] Guid projectId,
            [FromQuery] ImageSizeQueryModel imageSizeQueryModel,
            [FromQuery] ImageResizeOptionsQueryModel imageResizeOptionsQueryModel,
            [FromServices] GetImageFromProjectQuery getImageFromProjectQuery)
        {
            (string fileName, Stream stream) =
                await getImageFromProjectQuery.ExecuteAsync(projectId, imageSizeQueryModel,
                imageResizeOptionsQueryModel);

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Projects.Edit)]
        [HttpDelete("{projectId}/image")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteImage([FromRoute] Guid projectId,
            [FromServices] DeleteImageFromProjectCommand deleteImageFromProjectCommand)
        {
            await deleteImageFromProjectCommand.ExecuteAsync(projectId);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost("change-tree-parents")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> ChangeTreeParents(
           [FromBody] ChangeStagesTreeParentsModel changeTreeParentsModel,
           [FromServices] ChangeStagesTreeParentsCommand changeTreeParentsCommand)
        {
            await changeTreeParentsCommand.ExecuteAsync(changeTreeParentsModel);
            return Ok();
        }

        [Authorize]
        [HttpGet("{projectId}/name")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<string>> GetProjectNameById([FromRoute] Guid projectId,
            [FromServices] GetProjectNameByIdQuery getProjectNameByIdQuery)
        {
            return await getProjectNameByIdQuery.ExecuteAsync(projectId);
        }
    }
}
