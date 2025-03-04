using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MeisterSoft.Vector.Domain.Services.Licenses
{
    public interface ILicenseService
    {
        Task ActivateLicense(Guid licenseId);
        Task<ActionResult<bool>> IsReadonly();
    }
}
