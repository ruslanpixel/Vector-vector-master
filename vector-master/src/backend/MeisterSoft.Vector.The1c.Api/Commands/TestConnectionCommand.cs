using MeisterSoft.Vector.The1c.Api.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api.Commands
{
    public sealed class TestConnectionCommand
    {
        private readonly ConnectionTester _the1CConnectionTester;

        public TestConnectionCommand(ConnectionTester the1CConnectionTester)
        {
            _the1CConnectionTester = the1CConnectionTester;
        }

        public async Task<TestConnectionResultModel> ExecuteAsync(ZupSettingsModel zupSettingsModel)
        {
            return await _the1CConnectionTester.TestConnection(zupSettingsModel);
        }
    }
}
