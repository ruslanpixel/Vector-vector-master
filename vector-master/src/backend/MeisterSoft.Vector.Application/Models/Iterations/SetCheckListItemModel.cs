using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Iterations
{
    public class SetCheckListItemModel
    {
        [Required]
        public int? Index { get; set; }

        [Required]
        public bool? Value { get; set; }
    }
}
