using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.The1c.Api.Models
{
    public class ZupSettingsModel
    {
        [Required]

        public string Url { get; set; }

        [Required]

        public string Name { get; set; }

        [Required]

        public string Login { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
