using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class RecordsSelectorTests_GetUserRecords
    {
        private readonly RecordsSelector recordsSelector;

        private readonly Mock<IUsersWithProviderNameSelector> usersWithProviderNameSelectorMock;
        private readonly Mock<IUserDateActualTimeSelector> userDateActualTimeSelectorMock;

        private readonly List<UserWithProviderName> usersWithProviderName = new List<UserWithProviderName>();
        private readonly List<UserDateActualTime> usersDateActualTime = new List<UserDateActualTime>();

        public RecordsSelectorTests_GetUserRecords()
        {
            usersWithProviderNameSelectorMock = new Mock<IUsersWithProviderNameSelector>();
            userDateActualTimeSelectorMock = new Mock<IUserDateActualTimeSelector>();

            recordsSelector = new RecordsSelector(
                usersWithProviderNameSelectorMock.Object,
                userDateActualTimeSelectorMock.Object);

            usersWithProviderNameSelectorMock
                .Setup(selector => selector.GetUsersWithProviderName())
                .Returns(() => Task.FromResult((IEnumerable<UserWithProviderName>)usersWithProviderName));

            userDateActualTimeSelectorMock
                .Setup(selector => selector.GetUserDateActualTimes(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => Task.FromResult((IEnumerable<UserDateActualTime>)usersDateActualTime));
        }

        [Fact]
        public async Task UserWithRoles_DoesntActaulTime_AllDatesByUserExists()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(10);

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes();

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var expectedDates = (from, to).ToRange()
                .ToArray();
            var actualDatesByUser = records
                .Where(record => record.UserId == userId)
                .Select(record => record.Date)
                .OrderBy(date => date)
                .ToArray();
            Assert.Equal(expectedDates, actualDatesByUser);
        }

        [Fact]
        public async Task UserWithoutRoles_DoesntActaulTime_DoesntContains()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(10);

            InitUsers(CreateUserWithoutRoles(out var userId));
            InitActualTimes();

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var actualUserIds = records
                .Select(record => record.UserId)
                .ToArray();
            Assert.DoesNotContain(userId, actualUserIds);
        }

        [Fact]
        public async Task UserWithRoles_DoesntActaulTime_RecordsByUserOrderedByDate()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(10);

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes();

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var expectedOrderDates = (from, to)
                .ToRange()
                .ToArray();
            var recordByUserDates = records
                .Where(record => record.UserId == userId)
                .Select(record => record.Date)
                .ToArray();
            Assert.Equal(expectedOrderDates, recordByUserDates);
        }

        [Fact]
        public async Task UserWithRoles_HasActaulTime_RecordsByUserOrderedByDate()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(2);

            DateTime date = from.AddDays(1);

            int actualTime = 60;

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes(CreateTime(userId, date, actualTime));

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var expectedOrderDates = (from, to)
                .ToRange()
                .ToArray();
            var recordByUserDates = records
                .Where(record => record.UserId == userId)
                .Select(record => record.Date)
                .ToArray();
            Assert.Equal(expectedOrderDates, recordByUserDates);
        }

        [Fact]
        public async Task UserWithRoles_HasActaulTime_RecordsByUserNotDublicatedByDate()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(2);

            DateTime date = from.AddDays(1);

            int actualTime = 60;

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes(CreateTime(userId, date, actualTime));

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var recordsByUserAndDate = records
                .Where(record => record.UserId == userId)
                .Where(record => record.Date == date)
                .ToArray();
            Assert.Single(recordsByUserAndDate);
        }

        [Fact]
        public async Task UserWithRoles_DoesntActaulTime_ActaulTimeEqualsToZero()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(2);

            DateTime date = from.AddDays(1);

            int expectedActualTime = 0;

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes();

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var actualRecord = records.First(record => record.UserId == userId && record.Date == date);

            Assert.Equal(expectedActualTime, actualRecord.ActualMinutes);
        }

        [Fact]
        public async Task UserWithRoles_HasActaulTime_ActaulTimeEqualsToExpected()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(2);

            DateTime date = from.AddDays(1);

            int actualTime = 60;

            InitUsers(CreateUserWithRoles(out var userId));
            InitActualTimes(CreateTime(userId, date, actualTime));

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var actualRecord = records.First(record => record.UserId == userId && record.Date == date);

            Assert.Equal(actualTime, actualRecord.ActualMinutes);
        }

        [Fact]
        public async Task ManyUsersWithDifferentDisplayNames_UsersOrderedByDisplayName()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(2);

            DateTime date = from.AddDays(1);

            var names = new[]
            {
                "Zzz",
                "Aaa",
                "123",
                "Язь"
            };

            InitUsers(
                CreateUserWithRoles(out var _, names[0]),
                CreateUserWithRoles(out var _, names[1]),
                CreateUserWithRoles(out var _, names[2]),
                CreateUserWithRoles(out var _, names[3]));
            InitActualTimes();

            // Act
            var records = await recordsSelector.GetUserRecords(from, to);

            // Assert
            var expectedOrder = names
                .OrderBy(name => name)
                .ToArray();
            var actualOrder = records
                .Select(record => record.DisplayName)
                .Distinct()
                .ToArray();

            Assert.Equal(expectedOrder, actualOrder);
        }

        private void InitUsers(params UserWithProviderName[] usersWithProviderName)
        {
            this.usersWithProviderName.AddRange(usersWithProviderName);
        }

        private void InitActualTimes(params UserDateActualTime[] usersDateActualTime)
        {
            this.usersDateActualTime.AddRange(usersDateActualTime);
        }

        private UserWithProviderName CreateUserWithRoles(out Guid userId, string displayName = null)
        {
            var user = CreateUser(true, displayName);
            userId = user.UserId;

            return user;
        }

        private UserWithProviderName CreateUserWithoutRoles(out Guid userId)
        {
            var user = CreateUser(false);
            userId = user.UserId;

            return user;
        }

        private UserWithProviderName CreateUser(bool hasRoles, string displayName = null)
        {
            var user = new UserWithProviderName
            {
                UserId = Guid.NewGuid(),
                DisplayName = displayName ?? $"DisplayName_{Guid.NewGuid()}",
                ProviderName = $"ProviderName_{Guid.NewGuid()}",
                UserName = $"UserName{Guid.NewGuid()}",
                HasRoles = hasRoles
            };

            return user;
        }

        private UserDateActualTime CreateTime(Guid userId, DateTime date, int actualMinutes)
        {
            return new UserDateActualTime
            {
                UserId = userId,
                Date = date,
                ActualMinutes = actualMinutes
            };
        }
    }
}
