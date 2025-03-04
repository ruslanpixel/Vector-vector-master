using System;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Application.Queries.Attachments;
using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Mvc;

using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentsController : Controller
    {
        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpGet("{attachmentId}/download")]
        public async Task<IActionResult> GetAttachmentContent([FromRoute] Guid attachmentId,
            [FromServices] GetAttachmentContentQuery getAttachmentContentQuery)
        {
            (string fileName, Stream stream) = await getAttachmentContentQuery.ExecuteAsync(attachmentId);

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [RoleBasedAuthorize(ProjectManager, Teamleader, VectorRole.User)]
        [HttpGet("{attachmentId}")]
        public async Task<ActionResult<AttachmentModel>> GetAttachmentById([FromRoute] Guid attachmentId,
            [FromServices] GetAttachmentByIdQuery getAttachmentByIdQuery)
        {
            return await getAttachmentByIdQuery.ExecuteAsync(attachmentId);
        }
    }
}
