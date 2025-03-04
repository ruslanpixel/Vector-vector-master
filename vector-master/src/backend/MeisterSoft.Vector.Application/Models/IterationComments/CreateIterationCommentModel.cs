using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.IterationComments
{
    public class CreateIterationCommentModel
    {
        [Required]
        public Guid? IterationId { get; set; }

        [Required]
        public string Text { get; set; }
    }
}
