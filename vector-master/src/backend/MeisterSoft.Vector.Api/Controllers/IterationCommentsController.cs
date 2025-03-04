using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Attachments;
using MeisterSoft.Vector.Application.Commands.IterationComments;
using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Application.Queries.Attachments;
using MeisterSoft.Vector.Application.Queries.IterationComments;
using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IterationCommentsController : ControllerBase
    {
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpGet("{iterationCommentId}")]
        public async Task<ActionResult<IterationCommentModel>> GetIterationCommentById(
            [FromRoute] Guid iterationCommentId,
            [FromServices] GetIterationCommentByIdQuery getIterationCommentByIdQuery)
        {
            return await getIterationCommentByIdQuery.ExecuteAsync(iterationCommentId);
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(IterationCommentModel))]
        public async Task<ActionResult<IterationCommentModel>> CreateIterationComment(
            [FromBody] CreateIterationCommentModel createIterationCommentModel,
            [FromServices] CreateIterationCommentCommand createIterationCommentCommand)
        {
            var createdIterationComment =
                await createIterationCommentCommand.ExecuteAsync(createIterationCommentModel);

            return CreatedAtAction(nameof(GetIterationCommentById),
                routeValues: new { iterationCommentId = createdIterationComment.Id }, value: createdIterationComment);
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpPut("{iterationCommentId}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> UpdateIterationComment(
            [FromRoute] Guid iterationCommentId,
            [FromBody] UpdateIterationCommentModel updateIterationCommentModel,
            [FromServices] UpdateIterationCommentCommand updateIterationCommentCommand)
        {
            await updateIterationCommentCommand.ExecuteAsync(iterationCommentId, updateIterationCommentModel);

            return NoContent();
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpDelete("{iterationCommentId}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteIterationComment(
            [FromRoute] Guid iterationCommentId,
            [FromServices] DeleteIterationCommentCommand deleteIterationCommentCommand)
        {
            await deleteIterationCommentCommand.ExecuteAsync(iterationCommentId);

            return NoContent();
        }

        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpGet("{iterationCommentId}/attachments")]
        public async Task<ActionResult<AttachmentModel[]>> GetAttachments([FromRoute] Guid iterationCommentId,
            [FromServices] GetAttachmentsByIterationCommentQuery getAttachmentsByIterationCommentQuery)
        {
            return await getAttachmentsByIterationCommentQuery.ExecuteAsync(iterationCommentId);
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpPost("{iterationCommentId}/upload-attachment")]
        public async Task<ActionResult<AttachmentModel>> UploadAttachment([FromRoute] Guid iterationCommentId,
            [FromForm] IFormFile file,
            [FromServices] UploadAttachmentCommand uploadAttachmentCommand)
        {
            return await uploadAttachmentCommand.ExecuteAsync(iterationCommentId, file);
        }

        [LicenseRequired]
        [RoleBasedAuthorize(ProjectManager, Teamleader)]
        [HttpDelete("{iterationCommentId}/attachments/{attachmentId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> DeleteAttachment([FromRoute] Guid iterationCommentId,
            [FromRoute] Guid attachmentId,
            [FromServices] DeleteAttachmentCommand deleteAttachmentCommand)
        {
            await deleteAttachmentCommand.ExecuteAsync(iterationCommentId, attachmentId);

            return NoContent();
        }
    }
}
