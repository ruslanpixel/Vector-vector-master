using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class ChangeUserTaskStatusModel
    {
        [Required]
        public Guid? TaskId { get; set; }

        [Required]
        public UserTaskStatus? Status { get; set; }

        public string Message { get; set; }
    }
}
