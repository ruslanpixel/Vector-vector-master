using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class UpdateTeamModel
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }
    }
}
