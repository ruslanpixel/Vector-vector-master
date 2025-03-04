using System;

namespace MeisterSoft.Vector.Application.Models.Planning.ServiceTasksByUser
{
    public class TimeFundServiceTaskByUserModel
    {
        public Guid ServiceTaskId { get; set; }

        public TimeFundServiceTaskByUserDateModel[] Dates { get; set; }
    }
}