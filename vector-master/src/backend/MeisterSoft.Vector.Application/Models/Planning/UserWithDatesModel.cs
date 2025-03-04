using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class UserWithDatesModel
    {
        public Guid UserId { get; set; }

        public DateWithTotalPlannedMinutesModel[] Dates { get; set; }
    }
}
