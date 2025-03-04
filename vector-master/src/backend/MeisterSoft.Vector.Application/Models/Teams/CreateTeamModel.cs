using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class CreateTeamModel
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }
    }
}
