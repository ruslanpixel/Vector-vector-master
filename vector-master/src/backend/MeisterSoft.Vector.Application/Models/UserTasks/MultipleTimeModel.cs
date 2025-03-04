using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    public class MultipleTimeModel
    {
        public Guid? UserTaskId { get; set; }

        [Required]
        public Guid? UserId { get; set; }

        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        [Range(0, 24*60)]
        public int? Minutes { get; set; }

        [Required]
        public DateTime[] Days { get; set; }
    }
}
