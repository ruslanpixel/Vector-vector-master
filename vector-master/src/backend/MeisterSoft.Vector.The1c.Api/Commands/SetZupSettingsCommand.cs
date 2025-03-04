using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.The1c.Api.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api.Commands
{
    public class SetZupSettingsCommand
    {
        private readonly ConnectionTester _the1CConnectionTester;
        private readonly ZupSettingsService _zupSettingsService;

        public SetZupSettingsCommand(ConnectionTester the1CConnectionTester, ZupSettingsService zupSettingsService)
        {
            _the1CConnectionTester = the1CConnectionTester;
            _zupSettingsService = zupSettingsService;
        }

        public async Task ExecuteAsync(ZupSettingsModel zupSettingsModel)
        {
            var connectionResult = await _the1CConnectionTester.TestConnection(zupSettingsModel);

            if (connectionResult.IsSuccessful == false)
                throw new BadRequestException($"Invalid connection: {connectionResult.Error.ToString()}");

            await _zupSettingsService.SetZupSettings(zupSettingsModel);
        }
    }
}
