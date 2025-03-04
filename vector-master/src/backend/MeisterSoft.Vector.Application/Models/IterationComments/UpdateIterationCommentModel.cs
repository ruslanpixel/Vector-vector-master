using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.IterationComments
{
    public class UpdateIterationCommentModel
    {
        [Required]
        public string Text { get; set; }
    }
}
