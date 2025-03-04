using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class CreateStageMarkModel
    {
        [Required]
        public Guid? StageId { get; set; }

        [Required]
        public Guid? MarkId { get; set; }

        [Required]
        public DateRangeModel DateRange { get; set; }
    }
}
