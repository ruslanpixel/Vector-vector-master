using MeisterSoft.Vector.Application.Commands.Contacts;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Application.Queries.Contacts;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;

using static MeisterSoft.Vector.Api.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ContactModel[]>> GetAll(
            [FromServices] GetAllContactsQuery getAllContactsQuery)
        {
            return await getAllContactsQuery.ExecuteAsync();
        }

        [Authorize]
        [HttpGet("{contactId}")]
        public async Task<ActionResult<ContactModel>> GetById([FromRoute] Guid contactId,
            [FromServices] GetContactByIdQuery getContactByIdQuery)
        {
            return await getContactByIdQuery.ExecuteAsync(contactId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Contacts.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ContactModel))]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<ContactModel>> Create([FromBody] CreateContactModel createContactModel,
            [FromServices] CreateContactCommand createContactCommand)
        {
            var contact = await createContactCommand.ExecuteAsync(createContactModel);

            return CreatedAtAction(nameof(GetById), new { contactId = contact.Id }, contact);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Contacts.Edit)]
        [HttpPut("{contactId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Update([FromRoute] Guid contactId,
            [FromBody] UpdateContactModel updateContactModel,
            [FromServices] UpdateContactCommand updateContactCommand)
        {
            await updateContactCommand.ExecuteAsync(contactId, updateContactModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Contacts.Edit)]
        [HttpDelete("{contactId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> Delete([FromRoute] Guid contactId,
            [FromServices] DeleteContactCommand deleteContactCommand)
        {
            await deleteContactCommand.ExecuteAsync(contactId);

            return NoContent();
        }
    }
}
