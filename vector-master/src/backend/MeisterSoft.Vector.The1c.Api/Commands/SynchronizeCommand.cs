using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.The1c.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api.Commands
{
    public sealed class SynchronizeCommand
    {
        private readonly The1cSynchronizer _the1CSynchronizer;
        private readonly ZupSettingsService _zupSettingsService;

        public SynchronizeCommand(The1cSynchronizer the1CSynchronizer,
            ZupSettingsService zupSettingsService)
        {
            _the1CSynchronizer = the1CSynchronizer;
            _zupSettingsService = zupSettingsService;
        }

        public async Task ExecuteAsync()
        {
            ZupSettingsModel zupSettingsModel = await _zupSettingsService.GetZupSettings();

            if (zupSettingsModel == null)
                throw new BadRequestException("1C Zup settings is not set");

            // todo: сделать через событие
            await _the1CSynchronizer.Synchronize(zupSettingsModel);
        }
    }
}
