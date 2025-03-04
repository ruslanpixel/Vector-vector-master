using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using MeisterSoft.Vector.Application.Queries.Incomes;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Incomes;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    //todo: переделать роуты
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : ControllerBase
    {
        [PermissionBasedAuthorize(Stages.Read)]
        [Pagination]
        [HttpGet]
        public async Task<ActionResult<IncomeGetModel[]>> GetAll([FromQuery] Guid stageId,
            [FromServices] GetIncomesByStageIdQuery getIncomesByStageIdQuery)
        {
            return await getIncomesByStageIdQuery.ExecuteAsync(stageId);
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{incomeId}")]
        [ProducesResponseType(200, Type = typeof(IncomeGetModel))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<IncomeGetModel>> GetById([FromRoute] Guid incomeId,
            [FromServices] GetIncomeByIdQuery getIncomeByIdQuery)
        {
            return await getIncomeByIdQuery.ExecuteAsync(incomeId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(IncomeGetModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<IncomeGetModel>> Create([FromQuery] Guid stageId,
            [FromBody] IncomePostModel incomePostModel,
            [FromServices] CreateIncomeCommand createIncomeCommand)
        {
            var createdIncome = await createIncomeCommand.ExecuteAsync(stageId, incomePostModel);

            return CreatedAtAction(nameof(GetById), new { incomeId = createdIncome.Id }, createdIncome);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPut("{incomeId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<NoContentResult> Update([FromRoute] Guid incomeId, [FromBody] IncomePutModel incomePutModel,
            [FromServices] UpdateIncomeCommand updateIncomeCommand)
        {
            await updateIncomeCommand.ExecuteAsync(incomeId, incomePutModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpDelete("{incomeId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<NoContentResult> Delete([FromRoute] Guid incomeId,
            [FromServices] DeleteIncomeCommand deleteIncomeCommand)
        {
            await deleteIncomeCommand.ExecuteAsync(incomeId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [Pagination]
        [HttpGet("{incomeId}/documents")]
        [ProducesResponseType(200, Type = typeof(DocumentInfoModel[]))]
        [ProducesResponseType(204)]
        public async Task<ActionResult<DocumentInfoModel[]>> GetDocuments([FromRoute] Guid incomeId,
            [FromServices] GetDocumentsByIncomeQuery getDocumentsByIncomeQuery)
        {
            return await getDocumentsByIncomeQuery.ExecuteAsync(incomeId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost("{incomeId}/attach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> AttachDocuments([FromRoute] Guid incomeId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] AttachDocumentsToIncomeCommand attachDocumentsToIncomeCommand)
        {
            await attachDocumentsToIncomeCommand.ExecuteAsync(incomeId, documentIds);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost("{incomeId}/detach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> DetachDocuments([FromRoute] Guid incomeId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] DetachDocumentsFromIncomeCommand detachDocumentsFromIncomeCommand)
        {
            await detachDocumentsFromIncomeCommand.ExecuteAsync(incomeId, documentIds);

            return NoContent();
        }
    }
}
