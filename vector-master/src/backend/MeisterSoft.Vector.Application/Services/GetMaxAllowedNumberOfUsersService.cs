using LicenseClient;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public sealed class GetMaxAllowedNumberOfUsersService
    {
        private const int checkUserTimeoutInMinutes = 10;
        private const string currentNumberOfUsersKey = nameof(currentNumberOfUsersKey);

        private readonly ILicenseServiceClient _licenseServiceClient;
        private readonly IMemoryCache _memoryCache;

        public GetMaxAllowedNumberOfUsersService(ILicenseServiceClient licenseServiceClient, IMemoryCache memoryCache)
        {
            _licenseServiceClient = licenseServiceClient;
            _memoryCache = memoryCache;
        }

        public async Task<int> GetMaxAllowedNumberOfUsers(bool shouldUpdateCache)
        {
            var hasValueFromCache = _memoryCache
                .TryGetValue(currentNumberOfUsersKey, out int allowedNumberOfUsers);

            if (hasValueFromCache == false || shouldUpdateCache)
            {
                allowedNumberOfUsers = await _licenseServiceClient.GetNumberOfUsers() ?? int.MaxValue;
                _memoryCache.Set(currentNumberOfUsersKey, allowedNumberOfUsers,
                    TimeSpan.FromMinutes(checkUserTimeoutInMinutes));
            }

            return allowedNumberOfUsers;
        }
    }
}
