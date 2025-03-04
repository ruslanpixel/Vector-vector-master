using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Marks;
using MeisterSoft.Vector.Application.Commands.PartMarks;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.Marks.PredictData;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Application.Queries.MarkParameters;
using MeisterSoft.Vector.Application.Queries.Marks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Api.Permissions;
using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarksController : ControllerBase
    {
        [Obsolete("Использовать только дерево")]
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<MarkListModel[]>> GetAll(
            [FromServices] GetAllMarksQuery getAllMarksQuery)
        {
            return await getAllMarksQuery.ExecuteAsync();
        }

        [Authorize]
        [HttpGet("{markId}")]
        public async Task<ActionResult<MarkModel>> GetById([FromRoute] Guid markId,
            [FromServices] GetMarkByIdQuery getMarkByIdQuery)
        {
            return await getMarkByIdQuery.ExecuteAsync(markId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(MarkModel))]
        public async Task<ActionResult<MarkModel>> Create(
            [FromBody] CreateMarkModel createMarkModel,
            [FromServices] CreateMarkCommand createMarkCommand)
        {
            var createdMark = await createMarkCommand.ExecuteAsync(createMarkModel);

            return CreatedAtAction(nameof(MarksController.GetById), new { markId = createdMark.Id }, createdMark);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpPut("{markId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Update([FromRoute] Guid markId, [FromBody] UpdateMarkModel updateMarkModel,
            [FromServices] UpdateMarkCommand updateMarkCommand)
        {
            await updateMarkCommand.ExecuteAsync(markId, updateMarkModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpDelete("{markId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> Delete([FromRoute] Guid markId,
            [FromServices] DeleteMarkCommand deleteMarkCommand)
        {
            await deleteMarkCommand.ExecuteAsync(markId);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(MarkTemplateTasks))]
        [HttpPut("{markId}/template-tasks-order")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<NoContentResult> SetTemplateTasksOrder([FromRoute] Guid markId,
            [FromBody] IEnumerable<Guid> templateTasksIds,
            [FromServices] SetOrderByMarkCommand setOrderByMarkCommand)
        {
            await setOrderByMarkCommand.ExecuteAsync(markId, templateTasksIds);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(MarkTemplateTasks))]
        [HttpPost("{markId}/template-tasks-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<TemplateTaskModel[]>> CreateTemplateTasksFromFile([FromRoute] Guid markId,
           [FromForm] IFormFile file,
           [FromServices] CreateTemplateTasksFromFileCommand createTemplateTasksFromFileCommand)
        {
            return await createTemplateTasksFromFileCommand.ExecuteAsync(markId, file);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(MarkCheckLists))]
        [HttpPut("{markId}/check-list")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetCheckList([FromRoute] Guid markId,
           [Required] [FromBody] CheckListModel checkListModel,
           [FromServices] SetCheckListToMarkCommand setCheckListToMarkCommand)
        {
            await setCheckListToMarkCommand.ExecuteAsync(markId, checkListModel);

            return NoContent();
        }

        //todo: добавить группу тестов.
        [LicenseRequired]
        [PermissionBasedAuthorize(nameof(MarkCheckLists))]
        [HttpPost("{markId}/check-list-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<CheckListModel>> SetCheckListFromFile([FromRoute] Guid markId,
           [FromForm] IFormFile file,
           [FromServices] SetCheckListFromFileCommand setCheckListFromFileCommand)
        {
            return await setCheckListFromFileCommand.ExecuteAsync(markId, file);
        }

        /// <summary>
        /// Метод доступен только пользователю с ролью "Teamleader" необходим для определения возможности 
        /// редактирования марки и вложенных сущностей этим пользователем.
        /// </summary>
        [Authorize]
        [HttpGet("{markId}/editable")]
        [ProducesResponseType(200, Type = typeof(bool))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<bool>> IsEditableMark([FromRoute] Guid markId,
           [FromServices] IsEditableMarkQuery isEditableMarkQuery)
        {
            return await isEditableMarkQuery.ExecuteAsync(markId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpPost("{markId}/part")]
        [ProducesResponseType(200, Type = typeof(PartMarkModel))]
        [ProducesResponseType(404, Type = typeof(string))]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<PartMarkModel>> AddPartMark([FromRoute] Guid markId,
            [FromServices] AddPartMarkToMarkCommand addPartMarkToMarkCommand)
        {
            return await addPartMarkToMarkCommand.ExecuteAsync(markId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpDelete("{markId}/part")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> DeleteLastPartMark([FromRoute] Guid markId,
            [FromServices] DeleteLastPartMarkToMarkCommand deleteLastPartMarkToMarkCommand)
        {
            await deleteLastPartMarkToMarkCommand.ExecuteAsync(markId);

            return NoContent();
        }

        [Authorize]
        [HttpGet("{markOrPartMarkId}/parameters")]
        public async Task<ActionResult<MarkParameterModel[]>> GetMarkParameters(
            [FromRoute] Guid markOrPartMarkId,
            [FromServices] GetMarkParametersByMarkQuery geParametersByMarkQuery)
        {
            return await geParametersByMarkQuery.ExecuteAsync(markOrPartMarkId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPut("{markId}/formula")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetFormula([FromRoute] Guid markId,
           [Required] [FromBody]  FormulaModel formulaModel,
           [FromServices] SetFormulaToMarkCommand setFormulaToMarkCommand)
        {
            await setFormulaToMarkCommand.ExecuteAsync(markId, formulaModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPut("{markId}/formula/enabled")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<IActionResult> SetIsEnabledToFormula([FromRoute] Guid markId,
           [Required] [FromBody]  IsFormulaEnabledModel isFormulaEnabledModel,
           [FromServices] SetFormulaIsEnabledToMarkCommand setFormulaToMarkCommand)
        {
            await setFormulaToMarkCommand.ExecuteAsync(markId, isFormulaEnabledModel);

            return NoContent();
        }

        [LicenseRequired]
        [Authorize]
        [HttpGet("{markOrPartMarkId}/formula-data")]
        [ProducesResponseType(200, Type = typeof(FormulaDataModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<FormulaDataModel>> GetFormulaData([FromRoute] Guid markOrPartMarkId,
            [FromServices] GetFormulaDataFromMarkQuery getFormulaDataFromMarkQuery)
        {
            return await getFormulaDataFromMarkQuery.ExecuteAsync(markOrPartMarkId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpPost("{markId}/check")]
        [ProducesResponseType(200, Type = typeof(CheckModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<CheckModel>> CheckModel([FromRoute] Guid markId,
          [FromServices] GetCheckMarkModelQuery getCheckMarkModelQuery)
        {
            return await getCheckMarkModelQuery.ExecuteAsync(markId);
        }

        [PermissionBasedAuthorize(MarkParameters.Edit)]
        [HttpGet("{markOrPartMarkId}/predict-data")]
        public async Task<ActionResult<PredictDataModel>> GetPredictData(
           [FromRoute] Guid markOrPartMarkId,
           [FromServices] GetPredictDataByMarkQuery getPredictDataByMarkQuery)
        {
            return await getPredictDataByMarkQuery.ExecuteAsync(markOrPartMarkId);
        }
    }
}
