using System;
using System.Threading.Tasks;
using LicenseClient;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.AspNetCore.Mvc.Filters;
using TestIt.WebApi.Exceptions;

namespace MeisterSoft.Vector.Api.Infrastructure.Filters
{
    public class LicenseRequiredFilter : IAsyncActionFilter
    {
        private readonly ILicenseServiceClient _licenseServiceClient;
        private readonly IUsersClient _userClient;
        private readonly ICryptoManager _cryptoManager;
        private readonly IMaxNumberOfUsersService _maxNumberOfUsersService;
        private readonly ISettingsService _settingsService;

        public LicenseRequiredFilter(
            ILicenseServiceClient licenseServiceClient,
            IUsersClient userClient,
            ICryptoManager cryptoManager,
            IMaxNumberOfUsersService maxNumberOfUsersService,
            ISettingsService settingsService)
        {
            _licenseServiceClient = licenseServiceClient;
            _userClient = userClient;
            _cryptoManager = cryptoManager;
            _maxNumberOfUsersService = maxNumberOfUsersService;
            _settingsService = settingsService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.HasAttribute<LicenseRequiredAttribute>())
            {
                try
                {
                    if (await _licenseServiceClient.GetStatus() == false) // it also initialize ICryptoManager
                        throw new LicenseCheckFailedException("License problems (report to a program administrator)");
#if !DEBUG
                    await CheckActivationDate();
#endif

                    int allowedNumberOfUsers = await _maxNumberOfUsersService
                        .GetMaxNumberOfUsers(false);
                    int numberOfUsers = await _userClient
                        .CountUsersByRoles(string.Join(',', VectorRole.AllRoles()));

                    if (numberOfUsers > allowedNumberOfUsers)
                        throw new LicenseUsersAmountExceededException("License problems " +
                                                                      "(report to a program administrator)");
                }
                catch (LicenseServiceClientException ex)
                {
                    throw new LicenseCheckFailedException($"Error while checking a license " +
                                                          $"(report to a program administrator)", ex);
                }
            }

            await next.Invoke();
        }

#pragma warning disable IDE0051 // Remove unused private members
        private async Task CheckActivationDate()
#pragma warning restore IDE0051 // Remove unused private members
        {
            string stateInfo = await _settingsService.GetSetting(EnvironmentParameterName.StateInfoEnvironmentKey);

            if (stateInfo == null)
            {
                byte[] stateInfoBytes = await _licenseServiceClient.GetStateInfo();
                stateInfo = Convert.ToBase64String(stateInfoBytes);

                await _settingsService.SetSetting(EnvironmentParameterName.StateInfoEnvironmentKey, stateInfo);
            }

            DateTime activationDate = DateTime.Parse(_cryptoManager.DecryptAsString(stateInfo));

            double demoDaysLeft = (DateTime.UtcNow - activationDate).TotalDays - 30;

            bool isDemoStatus = (await _licenseServiceClient.GetDetailedStatus()).Status == LicenseClient.Models.LicenseStatus.Demo;
            if (demoDaysLeft > 1 && isDemoStatus)
                throw new LicenseDemoPeriodEndedException($"Demo expired {(int)demoDaysLeft} days ago");
        }
    }
}