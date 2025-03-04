using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests.Planning
{
    public static class PlanningLegendUserTaskModelExtensions
    {
        public static void DoesNotHasPerformer(this PlanningLegendUserTaskModel planningLegendUserTaskModel)
        {
            Assert.Null(planningLegendUserTaskModel.UserTaskId);
            Assert.Null(planningLegendUserTaskModel.UserId);
        }

        public static void HasStatus(this PlanningLegendUserTaskModel planningLegendUserTaskModel,
            UserTaskStatus userTaskStatus)
        {
            Assert.Equal(userTaskStatus, planningLegendUserTaskModel.UserTaskStatus);
        }

        public static void HasPerformer(this PlanningLegendUserTaskModel planningLegendUserTaskModel,
            TestUser testUser)
        {
            Assert.NotNull(planningLegendUserTaskModel.UserTaskId);
            Assert.Equal(testUser.Id, planningLegendUserTaskModel.UserId);
        }
    }
}
