using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class TaskCardInfoModel
    {
        public int PlannedMinutes { get; set; }

        public int ActualMinutes { get; set; }

        public int AvailableActualMinutes { get; set; }

        [JsonIgnore]
        internal Guid UserId { get; set; }
    }
}
