using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.ServiceTasks
{
    public class SetServiceTaskTimeModel
    {
        [Required]
        public Guid? ServiceTaskId { get; set; }

        [Required]
        public Guid? UserId { get; set; }

        [Required]
        [Range(0, 24 * 60)]
        public int? Minutes { get; set; }

        [Required]
        public DateTime[] Dates { get; set; }
    }
}
