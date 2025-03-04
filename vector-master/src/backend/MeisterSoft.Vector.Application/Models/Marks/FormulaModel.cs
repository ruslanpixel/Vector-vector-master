using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class FormulaModel
    {
        [Required]
        public string Formula { get; set; }
    }
}
