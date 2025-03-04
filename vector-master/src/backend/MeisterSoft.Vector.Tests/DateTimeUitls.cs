using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Tests
{
    public static class DateTimeUitls
    {
        public static DateTime ParseExact(string date)
        {
            return DateTime.ParseExact(date, "d.MM.yyyy", null);
        }
    }
}
