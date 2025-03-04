using MeisterSoft.Vector.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    public class MultipleStatusModel
    {
        public Guid? UserTaskId { get; set; }

        [Required]
        public Guid? UserId { get; set; }

        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        public TimesheetStatus? Status { get; set; }

        [Required]
        public DateTime[] Days { get; set; }
    }
}
