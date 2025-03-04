using System;

namespace MeisterSoft.Vector.Application.Models.Planning.TimeFund
{
    public class TimeFundDateModel
    {
        public DateTime Date { get; set; }

        public int AvailableWorkingMinutes { get; set; }

        public TimeFundDateModel()
        {

        }

        public TimeFundDateModel(DateTime date)
        {
            Date = date;
        }
    }
}