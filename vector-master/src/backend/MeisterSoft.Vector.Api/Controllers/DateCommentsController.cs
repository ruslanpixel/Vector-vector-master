using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.DateComments;
using MeisterSoft.Vector.Application.Models.DateComments;
using MeisterSoft.Vector.Application.Queries.DateComments;
using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Domain.VectorRole;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DateCommentsController : ControllerBase
    {
        [LicenseRequired]
        [RoleBasedAuthorize(Teamleader, VectorRole.User)]
        [HttpPost]
        [ProducesResponseType(200, Type = typeof(DateCommentModel))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<DateCommentModel>> CreateComment(
           [FromBody] CreateDateCommentModel createDateCommentModel,
           [FromServices] CreateDateCommentCommand createDateCommentCommand)
        {
            return await createDateCommentCommand.ExecuteAsync(createDateCommentModel);
        }

        [RoleBasedAuthorize(Teamleader, VectorRole.User)]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(DateCommentListModel[]))]
        [ProducesResponseType(400, Type = typeof(string))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<DateCommentListModel[]>> GetComments(
            [Required] [FromQuery] Guid userTaskId,
            [Required] [FromQuery] DateTime date,
            [FromServices] GetDateCommentsQuery getDateCommentsQuery)
        {
            return await getDateCommentsQuery.ExecuteAsync(userTaskId, date);
        }
    }
}