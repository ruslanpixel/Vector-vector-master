using MeisterSoft.Vector.The1c.Api.Models;

namespace MeisterSoft.Vector.The1c.Api
{
    public interface IZupClientFactory
    {
        IZupClient Create(ZupSettingsModel zupSettingsModel);
    }
}