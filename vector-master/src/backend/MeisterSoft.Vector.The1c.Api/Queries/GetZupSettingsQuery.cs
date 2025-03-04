using MeisterSoft.Vector.The1c.Api.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api.Queries
{
    public sealed class GetZupSettingsQuery
    {
        private readonly ZupSettingsService _zupSettingsService;

        public GetZupSettingsQuery(ZupSettingsService zupSettingsService)
        {
            _zupSettingsService = zupSettingsService;
        }

        public async Task<ZupSettingsModel> ExecuteAsync()
        {
            var zupSettingsModel = await _zupSettingsService.GetZupSettings();

            if (zupSettingsModel == null)
                return new ZupSettingsModel();

            zupSettingsModel.Password = null;

            return zupSettingsModel;
        }
    }
}
