using System;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public static class PercentageOfCompletion
    {
        public static double? Calculate(int totalPlannedMinutes, int totalActualMinutes)
        {
            unchecked
            {
                var result = (double)totalActualMinutes / totalPlannedMinutes * 100;

                if (double.IsNaN(result) || double.IsInfinity(result))
                    return null;

                return Math.Round(result, 1);
            }
        }

        public static double? Calculate(TimeSpan totalPlannedTime, TimeSpan totalActualTime)
        {
            return Calculate((int)totalPlannedTime.TotalMinutes, (int)totalActualTime.TotalMinutes);
        }
    }
}
