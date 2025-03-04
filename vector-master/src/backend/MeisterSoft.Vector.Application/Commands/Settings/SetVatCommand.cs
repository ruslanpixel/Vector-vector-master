using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;

namespace MeisterSoft.Vector.Application.Commands.Settings
{
    public sealed class SetVatCommand
    {
        private const decimal minVat = 0;
        private const decimal maxVat = 100;

        private readonly ISettingsService _settingsService;

        public SetVatCommand(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task ExecuteAsync(decimal vat)
        {
            if (vat < minVat || vat > maxVat)
                throw new BadRequestException($"the VAT must be in the range from {minVat} to {maxVat}");

            await _settingsService.SetSetting(EnvironmentParameterName.VatKey, vat.ToString());
        }
    }
}
