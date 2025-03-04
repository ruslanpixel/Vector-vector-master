using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.Iterations
{
    public class IterationDateRangeModel
    {
        public DateTime Start { get; set; }

        public DateTime? End { get; set; }

        public IterationDateRangeModel(DateTime startDate, DateTime? endDate)
        {
            Start = startDate;
            End = endDate;
        }
    }
}
