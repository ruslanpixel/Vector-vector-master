using System;

namespace MeisterSoft.Vector.Application.Models.Planning.ServiceTasksByUser
{
    public class TimeFundServiceTasksUserModel
    {
        public Guid UserId { get; set; }

        public TimeFundServiceTaskByUserModel[] ServiceTasks { get; set; }
    }
}