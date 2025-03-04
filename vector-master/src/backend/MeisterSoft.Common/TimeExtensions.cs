using System;

namespace MeisterSoft.Common
{
    public static class TimeExtensions
    {
        public static int ToHours(this int minutes)
        {
            return (int)Math.Round((double)minutes / 60, 0);
        }
    }
}
