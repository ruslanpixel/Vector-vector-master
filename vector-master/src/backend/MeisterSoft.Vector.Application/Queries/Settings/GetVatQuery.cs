using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Settings
{
    public sealed class GetVatQuery
    {
        private const decimal defaultVat = 20;

        private readonly ISettingsService _settingsService;

        public GetVatQuery(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<decimal> ExecuteAsync()
        {
            string vat = await _settingsService.GetSetting(EnvironmentParameterName.VatKey);

            if (vat == null)
                return defaultVat;

            if (decimal.TryParse(vat, out decimal result) == false)
                return defaultVat;

            return result;
        }
    }
}