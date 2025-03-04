using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Expenses;
using MeisterSoft.Vector.Application.Queries.Expenses;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        [PermissionBasedAuthorize(Stages.Read)]
        [Pagination]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ExpenseGetModel[]))]
        [ProducesResponseType(204)]
        public async Task<ActionResult<ExpenseGetModel[]>> GetAll([FromQuery] Guid stageId,
            [FromServices] GetExpensesByStageIdQuery getExpensesByStageIdQuery)
        {
            return await getExpensesByStageIdQuery.ExecuteAsync(stageId);
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [HttpGet("{expenseId}")]
        [ProducesResponseType(200, Type = typeof(ExpenseGetModel))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<ExpenseGetModel>> GetById([FromRoute] Guid expenseId,
            [FromServices] GetExpenseByIdQuery getExpenseByIdQuery)
        {
            return await getExpenseByIdQuery.ExecuteAsync(expenseId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ExpenseGetModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Create([FromQuery] Guid stageId, [FromBody] ExpensePostModel expensePostModel,
            [FromServices] CreateExpenseCommand createExpeseCommand)
        {
            var createdExpense = await createExpeseCommand.ExecuteAsync(stageId, expensePostModel);

            return CreatedAtAction(nameof(GetById), new { expenseId = createdExpense.Id }, createdExpense);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPut("{expenseId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Update([FromRoute] Guid expenseId, [FromBody] ExpensePutModel expensePutModel,
            [FromServices] UpdateExpenseCommand updateExpenseCommand)
        {
            await updateExpenseCommand.ExecuteAsync(expenseId, expensePutModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpDelete("{expenseId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> Delete([FromRoute] Guid expenseId,
            [FromServices] DeleteExpenseCommand deleteExpenseCommand)
        {
            await deleteExpenseCommand.ExecuteAsync(expenseId);

            return NoContent();
        }

        [PermissionBasedAuthorize(Stages.Read)]
        [Pagination]
        [HttpGet("{expenseId}/documents")]
        [ProducesResponseType(200, Type = typeof(DocumentInfoModel[]))]
        [ProducesResponseType(204)]
        public async Task<ActionResult<DocumentInfoModel[]>> GetDocuments([FromRoute] Guid expenseId,
            [FromServices] GetDocumentsByExpenseQuery getDocumentsByExpenseQuery)
        {
            return await getDocumentsByExpenseQuery.ExecuteAsync(expenseId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost("{expenseId}/attach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> AttachDocuments([FromRoute] Guid expenseId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] AttachDocumentsToExpenseCommand attachDocumentsToExpenseCommand)
        {
            await attachDocumentsToExpenseCommand.ExecuteAsync(expenseId, documentIds);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Stages.Edit)]
        [HttpPost("{expenseId}/detach-documents")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<IActionResult> DetachDocuments([FromRoute] Guid expenseId,
            [FromBody] [Required] IEnumerable<Guid> documentIds,
            [FromServices] DetachDocumentsFromExpenseCommand detachDocumentsFromExpenseCommand)
        {
            await detachDocumentsFromExpenseCommand.ExecuteAsync(expenseId, documentIds);

            return NoContent();
        }
    }
}
