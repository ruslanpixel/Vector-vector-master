using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class UpdateStageMaskModel
    {
        [Required]
        public DateRangeModel DateRange { get; set; }

        public string Description { get; set; }

        [Required]
        public IdModel[] Documents { get; set; }

        [Required]
        public Guid[] TeamIds { get; set; }
    }
}
