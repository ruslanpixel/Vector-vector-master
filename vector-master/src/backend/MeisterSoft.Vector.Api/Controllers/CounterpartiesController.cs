using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models.Counterparies;
using Microsoft.AspNetCore.Mvc;
using MeisterSoft.Vector.Application.Commands.Counterparties;
using System; 
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Mime;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Counterparties;
using Microsoft.AspNetCore.Authorization;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CounterpartiesController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CounterpartyModel>>> GetAll(
            [FromServices]IGetAllCounterpartiesQuery getAllCounterparties)
        {
            return (await getAllCounterparties.ExecuteAsync()).ToList();
        }

        // For only tests
        [LicenseRequired]
        [PermissionBasedAuthorize(Counterparties.Edit)]
        [HttpPost]
        public async Task<ActionResult<CounterpartyModel>> CreateCounterparty(
            [FromBody] CreateCounterpartyModel createCounterpartyModel,
            [FromServices] CreateCounterpartyCommand createCounterpartyCommand)
        {
            return await createCounterpartyCommand.ExecuteAsync(createCounterpartyModel);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Counterparties.Edit)]
        [HttpPut("{counterpartyId}/image")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> SetImage([FromRoute] Guid counterpartyId, [FromForm] IFormFile file,
            [FromServices] SetImageToCounterpartyCommand setImageToCounterpartyCommand)
        {
            await setImageToCounterpartyCommand.ExecuteAsync(counterpartyId, file);

            return NoContent();
        }

        [Authorize]
        [HttpGet("{counterpartyId}/image")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetImage([FromRoute] Guid counterpartyId,
            [FromQuery] ImageSizeQueryModel imageSizeQueryModel,
            [FromQuery] ImageResizeOptionsQueryModel imageResizeOptionsQueryModel,
            [FromServices] GetImageFromCounterpartyQuery getImageFromCounterpartyQuery)
        {
            (string fileName, Stream stream) =
                await getImageFromCounterpartyQuery.ExecuteAsync(counterpartyId, imageSizeQueryModel,
                imageResizeOptionsQueryModel);

            return File(stream, MediaTypeNames.Application.Octet, fileName);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Counterparties.Edit)]
        [HttpDelete("{counterpartyId}/image")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteImage([FromRoute] Guid counterpartyId,
            [FromServices] DeleteImageFromCounterpartyCommand deleteImageFromCounterpartyCommand)
        {
            await deleteImageFromCounterpartyCommand.ExecuteAsync(counterpartyId);

            return NoContent();
        }
    }
}
