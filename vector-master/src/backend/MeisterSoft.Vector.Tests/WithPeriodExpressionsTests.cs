using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using System;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class WithPeriodExpressionsTests
    {
        [Theory]
        // 1
        [InlineData(06, 09, 05, 10, true)]
        [InlineData(05, 09, 05, 10, true)]
        [InlineData(06, 10, 05, 10, true)]
        [InlineData(05, 10, 05, 10, true)]
        // 2
        [InlineData(06, 11, 05, 10, true)]
        [InlineData(05, 11, 05, 10, true)]
        [InlineData(10, 11, 05, 10, true)]
        // 3
        [InlineData(04, 06, 05, 10, true)]
        [InlineData(04, 05, 05, 10, true)]
        [InlineData(04, 10, 05, 10, true)]
        // 4
        [InlineData(11, 12, 05, 10, false)]
        // 5
        [InlineData(03, 04, 05, 10, false)]
        // 6
        [InlineData(04, 11, 05, 10, true)]
        public void GetIntersectionExpression(int startDay, int endDay, int entityStartDay, int entityEndDay,
            bool expectedExpressionResult)
        {
            // Arrange
            DateTime startDate = new DateTime(2018, 12, startDay);
            DateTime endDate = new DateTime(2018, 12, endDay);
            DateTime entityStartDate = new DateTime(2018, 12, entityStartDay);
            DateTime entityEndDate = new DateTime(2018, 12, entityEndDay);

            WithPeriodExpressions entityWithPeriodExpressions = new WithPeriodExpressions();

            // Act
            var expression = entityWithPeriodExpressions.GetIntersectionExpression<Project>(startDate, endDate);

            // Assert
            var entity = CreateEntityWithPeriod(entityStartDate, entityEndDate);
            bool expressionResult = expression.Compile().Invoke(entity);
            Assert.Equal(expectedExpressionResult, expressionResult);
        }

        //todo: переделать на другую сущность
        private Project CreateEntityWithPeriod(DateTime startDate, DateTime endDate)
        {
            Project project = new Project();
            project.SetPeriod(new Period(startDate, endDate));

            return project;
        }
    }
}
