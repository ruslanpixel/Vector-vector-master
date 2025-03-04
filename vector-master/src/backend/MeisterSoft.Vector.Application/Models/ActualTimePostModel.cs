using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class ActualTimePostModel
    {
        public Guid? UserTaskId { get; set; }

        [Required]
        public DateTime? Date { get; set; }

        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        public Guid? UserId { get; set; }

        [Required]
        [Range(0, 24 * 60)]
        public int? Minutes { get; set; }
    }
}
