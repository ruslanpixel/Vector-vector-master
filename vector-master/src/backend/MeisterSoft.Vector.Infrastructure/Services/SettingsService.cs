using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Services
{
    public sealed class SettingsService : ISettingsService
    {
        private readonly DefaultContext _defaultContext;

        public SettingsService(DefaultContext defaultContext)
        {
            _defaultContext = defaultContext;
        }

        public async Task<string> GetSetting(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var environmentParameter = await _defaultContext.EnvironmentParameters
                .AsNoTracking()
                .FirstOrDefaultAsync(env => env.Key == key);

            return environmentParameter?.Value ?? null;
        }

        public async Task SetSetting(string key, string value)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var environmentParameter = await _defaultContext.EnvironmentParameters
                .FirstOrDefaultAsync(env => env.Key == key);

            if (environmentParameter != null)
            {
                environmentParameter.Value = value;
            }
            else
            {
                environmentParameter = new EnvironmentParameter
                {
                    Key = key,
                    Value = value
                };

                _defaultContext.EnvironmentParameters.Add(environmentParameter);
            }

            await _defaultContext.SaveChangesAsync();
        }
    }
}
