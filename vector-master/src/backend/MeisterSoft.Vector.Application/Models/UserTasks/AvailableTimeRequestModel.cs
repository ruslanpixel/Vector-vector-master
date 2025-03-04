using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    public class AvailableTimeRequestModel
    {
        public Guid UserId { get; set; }

        public DateTime[] Dates { get; set; }
    }
}
