using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Documents;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Application.Queries.Documents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        [Authorize]
        [Pagination]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(DocumentInfoModel[]))]
        public async Task<ActionResult<DocumentInfoModel[]>> GetAll(
            [FromServices] GetDocumentsQuery getDocumentsQuery)
        {
            return await getDocumentsQuery.ExecuteAsync();
        }

        [Authorize]
        [HttpGet("{documentId}/file")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> GetById([FromRoute] Guid documentId,
            [FromServices] GetDocumentContentQuery getDocumentContentQuery)
        {
            (string fileName, Stream stream) = await getDocumentContentQuery.ExecuteAsync(documentId);

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [LicenseRequired]
        [Authorize]
        [HttpPost("file")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(201, Type = typeof(DocumentInfoModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> Create([FromForm] IFormFile file,
            [FromServices] CreateDocumentCommand createDocumentCommand)
        {
            var document = await createDocumentCommand.ExecuteAsync(file);

            return CreatedAtAction(nameof(GetById), new { documentId = document.Id }, document);
        }

        [LicenseRequired]
        [Authorize]
        [HttpDelete("{documentId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Delete([FromRoute] Guid documentId,
            [FromServices] DeleteDocumentCommand deleteDocumentCommand)
        {
            await deleteDocumentCommand.ExecuteAsync(documentId);

            return NoContent();
        }

        [Authorize]
        [HttpGet("{documentId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<DocumentInfoModel>> GetDocumentById([FromRoute] Guid documentId,
            [FromServices] GetDocumentByIdQuery getDocumentByIdQuery)
        {
            return await getDocumentByIdQuery.ExecuteAsync(documentId);
        }
    }
}
