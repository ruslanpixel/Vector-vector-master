using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    public class UserTaskModel
    {
        [Required]
        public Guid? UserId { get; set; }

        [Required]
        public Guid? TaskId { get; set; }
    }
}
