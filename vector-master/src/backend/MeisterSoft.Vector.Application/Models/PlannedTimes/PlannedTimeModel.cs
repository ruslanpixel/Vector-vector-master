using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Models
{
    public class PlannedTimeModel
    {
        [Required]
        public Guid? UserId { get; set; }

        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        public DateTime? Date { get; set; }

        [Required]
        [Range(0, 24 * 60)]
        public int? Minutes { get; set; }
    }
}
