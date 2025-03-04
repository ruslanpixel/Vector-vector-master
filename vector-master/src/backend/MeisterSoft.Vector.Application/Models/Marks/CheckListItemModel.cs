using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class CheckListItemModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public bool[] Inspectors { get; set; }
    }
}
