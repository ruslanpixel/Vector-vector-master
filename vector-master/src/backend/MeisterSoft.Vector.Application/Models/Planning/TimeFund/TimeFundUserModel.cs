using System;

namespace MeisterSoft.Vector.Application.Models.Planning.TimeFund
{
    public class TimeFundUserModel
    {
        public Guid UserId { get; set; }

        public TimeFundDateModel[] Dates { get; set; }
    }
}