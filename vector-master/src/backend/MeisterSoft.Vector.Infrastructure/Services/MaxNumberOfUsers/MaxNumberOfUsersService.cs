using System;
using System.Threading.Tasks;
using LicenseClient;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.Extensions.Caching.Memory;

namespace MeisterSoft.Vector.Infrastructure.Services.MaxNumberOfUsers
{
    public class MaxNumberOfUsersService : IMaxNumberOfUsersService
    {
        private const int CheckUserTimeoutInMinutes = 10;
        private const string CurrentNumberOfVectorUsersKey = nameof(CurrentNumberOfVectorUsersKey);

        private readonly ILicenseServiceClient _licenseServiceClient;
        private readonly IMemoryCache _memoryCache;

        public MaxNumberOfUsersService(ILicenseServiceClient licenseServiceClient, IMemoryCache memoryCache)
        {
            _licenseServiceClient = licenseServiceClient;
            _memoryCache = memoryCache;
        }

        // todo: make it a query

        public async Task<int> GetMaxNumberOfUsers(bool shouldUpdateCache)
        {
            var hasValueFromCache = _memoryCache
                .TryGetValue(CurrentNumberOfVectorUsersKey, out int allowedNumberOfUsers);

            if (hasValueFromCache == false || shouldUpdateCache)
            {
                allowedNumberOfUsers = await _licenseServiceClient.GetNumberOfUsers() ?? int.MaxValue;
                _memoryCache.Set(CurrentNumberOfVectorUsersKey, allowedNumberOfUsers,
                    TimeSpan.FromMinutes(CheckUserTimeoutInMinutes));
            }

            return allowedNumberOfUsers;
        }
    }
}
