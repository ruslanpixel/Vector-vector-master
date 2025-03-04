using System;
using System.Threading.Tasks;
using LicenseClient;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Services.Licenses;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeisterSoft.Vector.Infrastructure.Services.Licenses
{
    public class LicenseService : ILicenseService
    {
        private readonly IMaxNumberOfUsersService _maxNumberOfUsersService;
        private readonly IUserClientFacade _userClientFacade;
        private readonly ILicenseServiceClient _licenseServiceClient;

        public LicenseService(
            IMaxNumberOfUsersService maxNumberOfUsersService,
            IUserClientFacade userClientFacade,
            ILicenseServiceClient licenseServiceClient)
        {
            _maxNumberOfUsersService = maxNumberOfUsersService;
            _userClientFacade = userClientFacade;
            _licenseServiceClient = licenseServiceClient;
        }

        public async Task ActivateLicense(Guid licenseId)
        {
            await _licenseServiceClient.ActivateLicense(licenseId);

            await _maxNumberOfUsersService.GetMaxNumberOfUsers(true);
        }

        public async Task<ActionResult<bool>> IsReadonly()
        {
            bool isCurrentLicenseValid = await _licenseServiceClient.GetStatus();
            if (isCurrentLicenseValid == false)
                return true;

            int numberOfUsers =
                await _userClientFacade.CountUsersByRoles(string.Join(',', VectorRole.AllRoles()));
            int allowedNumberOfUsers =
                await _maxNumberOfUsersService.GetMaxNumberOfUsers(false);

            return numberOfUsers > allowedNumberOfUsers;
        }
    }
}