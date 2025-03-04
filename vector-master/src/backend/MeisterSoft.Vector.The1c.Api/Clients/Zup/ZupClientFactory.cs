using MeisterSoft.Vector.The1c.Api.Models;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class ZupClientFactory : IZupClientFactory
    {
        public IZupClient Create(ZupSettingsModel zupSettingsModel)
        {
            return new ZupClient(zupSettingsModel);
        }
    }
}
