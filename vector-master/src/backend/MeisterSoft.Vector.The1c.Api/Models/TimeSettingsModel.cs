using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.The1c.Api.Models
{
    public class TimeSettingsModel
    {
        [Range(0, 24)]
        public int ClockTimeOfSynchronization { get; set; }
    }
}
