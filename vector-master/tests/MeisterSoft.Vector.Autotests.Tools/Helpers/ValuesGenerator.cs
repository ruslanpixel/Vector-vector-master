using System;

namespace MeisterSoft.Vector.Autotests.Tools.Helpers
{
    public static class ValuesGenerator
    {
        private static Random mainRandom = new Random();

        public static int GetRandomInt()
        {
            return mainRandom.Next();
        }

        public static int GetRandomInt(int maxValue)
        {
            return mainRandom.Next(maxValue);
        }

        public static int GetRandomInt(int minValue, int maxValue)
        {
            return mainRandom.Next(minValue, maxValue);
        }

        public static double GetRandomDouble()
        {
            return mainRandom.NextDouble();
        }

        public static string GetUniqueString(int requiredStringLength = 0)
        {
            string fullString = Guid.NewGuid().ToString().Replace("-", string.Empty);
            if (requiredStringLength >= 1)
            {
                if (requiredStringLength > fullString.Length)
                {
                    throw new Exception($"Unique value string can have maximum length of '{fullString.Length}' symbols!");
                }
                fullString = fullString.Substring(0, requiredStringLength);
            }
            return fullString;
        }
    }
}
