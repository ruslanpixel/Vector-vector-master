using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    public class GetUserTaskStatusQueryModel
    {
        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        public Guid? UserId { get; set; }
    }
}
