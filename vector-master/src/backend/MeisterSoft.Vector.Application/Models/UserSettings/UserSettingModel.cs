using Newtonsoft.Json.Linq;

namespace MeisterSoft.Vector.Application.Models.UserSettings
{
    public class UserSettingModel
    {
        public string Key { get; set; }

        public JObject Data { get; set; }
    }
}
