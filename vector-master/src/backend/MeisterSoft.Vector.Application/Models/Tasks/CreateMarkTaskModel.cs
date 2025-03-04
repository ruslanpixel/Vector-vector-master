using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class CreateMarkTaskModel
    {
        [Required]
        public Guid? StageMarkId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        public TaskPerformerModel Performer { get; set; }
    }
}
