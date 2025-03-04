using MeisterSoft.Vector.Charting;
using System;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class DateTimeExtensionsTests
    {
        [Theory]
        [InlineData(10, 16)]
        [InlineData(11, 16)]
        [InlineData(12, 16)]
        [InlineData(13, 16)]
        [InlineData(14, 16)]
        [InlineData(15, 16)]
        [InlineData(16, 16)]
        public void GetLastDayOfWeek(int day, int expectedDay)
        {
            // Arrange
            DateTime date = new DateTime(2020, 2, day);
            DateTime expectedResult = new DateTime(2020, 2, expectedDay);

            // Act
            DateTime result = date.GetLastDayOfWeek();

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [InlineData(10, 10)]
        [InlineData(11, 10)]
        [InlineData(12, 10)]
        [InlineData(13, 10)]
        [InlineData(14, 10)]
        [InlineData(15, 10)]
        [InlineData(16, 10)]
        public void GetMonday(int day, int expectedDay)
        {
            // Arrange
            DateTime date = new DateTime(2020, 2, day);
            DateTime expectedResult = new DateTime(2020, 2, expectedDay);

            // Act
            DateTime result = date.GetMonday();

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
