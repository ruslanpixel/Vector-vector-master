using LicenseClient;
using LicenseClient.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services.Licenses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
 
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicensesController : ControllerBase
    {
        private readonly ILicenseServiceClient _licenseServiceClient;

        public LicensesController(
            ILicenseServiceClient licenseServiceClient)
        {
            _licenseServiceClient = licenseServiceClient;
        }

        [AllowAnonymous]
        [HttpGet("status")]
        public async Task<ActionResult<bool>> GetStatus()
        {
            return await _licenseServiceClient.GetStatus();
        }

        [AllowAnonymous]
        [HttpGet("detailed-status")]
        public async Task<ActionResult<LicenseStatusModel>> GetDetailedStatus()
        {
            return await _licenseServiceClient.GetDetailedStatus();
        }

        [AllowAnonymous]
        [HttpGet("number-users")]
        public async Task<ActionResult<int?>> GetNumberOfUsers()
        {
            return await _licenseServiceClient.GetNumberOfUsers();
        }

        [AllowAnonymous]
        [HttpGet("serverId")]
        public async Task<ActionResult<string>> GetServerId()
        {
            return await _licenseServiceClient.GetServerId();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ICollection<LicenseTicket>>> GetAllLicenses()
        {
            return await _licenseServiceClient.GetAllLicenses();
        }

        [PermissionBasedAuthorize(Licenses.Edit)]
        [HttpPost]
        [ProducesResponseType(200, Type = typeof(LicenseTicket))]
        [ProducesResponseType(400, Type = typeof(string))]
        public async Task<ActionResult<LicenseTicket>> UploadLicense([FromBody] string licenseContentBase64)
        {
            if (string.IsNullOrWhiteSpace(licenseContentBase64))
                throw new BadRequestException("licenseContentBase64 is empty!");

            try
            {
                return await _licenseServiceClient.UploadLicense(licenseContentBase64);
            }
            catch (LicenseServiceClientException exc)
            {
                throw new BadRequestException(exc.Message, exc);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<License>> GetLicense([FromRoute] Guid id)
        {
            try
            {
                return await _licenseServiceClient.GetLicense(id);
            }
            catch (LicenseServiceClientException exc)
            {
                throw new NotFoundException("License is not found", exc);
            }
        }

        [PermissionBasedAuthorize(Licenses.Read)]
        [HttpGet("active")]
        public async Task<ActionResult<Guid?>> ActiveLicense()
        {
            return await _licenseServiceClient.GetActiveLicenseId();
        }

        [PermissionBasedAuthorize(Licenses.Edit)]
        [HttpPut("active/{id}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> ActivateLicense([FromRoute] Guid id,
            [FromServices] ILicenseService licenseService)
        {
            try
            {
                await licenseService.ActivateLicense(id);
            }
            catch (LicenseServiceClientException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            return NoContent();
        }

        [PermissionBasedAuthorize(Licenses.Edit)]
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> DeleteLicense([FromRoute] Guid id)
        {
            await _licenseServiceClient.DeleteLicense(id);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("readonly")]
        public async Task<ActionResult<bool>> IsReadonly([FromServices] ILicenseService licenseService)
        {
            return await licenseService.IsReadonly();
        }
    }
}