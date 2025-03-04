using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests.Planning
{
    public static class PlanningLegendModelExtensions
    {
        public static PlanningLegendUserTaskModel GetTask(this PlanningLegendModel planningLegendModel,
          TaskModel markTask)
        {
            if (planningLegendModel is null)
                throw new ArgumentNullException(nameof(planningLegendModel));

            if (markTask is null)
                throw new ArgumentNullException(nameof(markTask));

            foreach (var project in planningLegendModel.Projects)
                foreach (var stage in project.Stages)
                    foreach (var stageMark in stage.StageMarks)
                        foreach (var userTask in stageMark.UserTasks)
                            if (userTask.TaskId == markTask.Id)
                                return userTask;

            throw new ArgumentException($"{nameof(PlanningLegendModel)} does not contains " +
                $"{nameof(PlanningLegendUserTaskModel)} with taskId = '{markTask.Id}'");
        }

        public static void TaskContains(this PlanningLegendModel planningLegendModel,
            TaskModel markTask, out PlanningLegendUserTaskModel planningLegendUserTaskModel)
        {
            var allUserTasks = GetAllUserTasks(planningLegendModel);
            var allTaskIds = GetUserTaskIds(allUserTasks);

            Assert.Contains(markTask.Id, allTaskIds);

            planningLegendUserTaskModel = allUserTasks.First(userTask => userTask.TaskId == markTask.Id);
        }


        public static void TaskSingleContains(this PlanningLegendModel planningLegendModel,
            TaskModel markTask, out PlanningLegendUserTaskModel planningLegendUserTaskModel)
        {
            var allUserTasks = GetAllUserTasks(planningLegendModel);
            var allTaskIds = GetUserTaskIds(allUserTasks);

            Assert.Single(allTaskIds, taskId => taskId == markTask.Id);

            planningLegendUserTaskModel = allUserTasks.First(userTask => userTask.TaskId == markTask.Id);
        }

        public static void TaskDoesNotContains(this PlanningLegendModel planningLegendModel,
            TaskModel markTask)
        {
            var allUserTasks = GetAllUserTasks(planningLegendModel);
            var allTaskIds = GetUserTaskIds(allUserTasks);

            Assert.DoesNotContain(markTask.Id, allTaskIds);
        }

        private static IEnumerable<Guid> GetUserTaskIds(IEnumerable<PlanningLegendUserTaskModel> userTasks)
        {
            return userTasks
                .Select(userTask => userTask.TaskId)
                .ToArray();
        }

        private static IEnumerable<PlanningLegendUserTaskModel> GetAllUserTasks(PlanningLegendModel planningLegendModel)
        {
            return planningLegendModel.Projects
                .SelectMany(project => project.Stages)
                .SelectMany(stage => stage.StageMarks)
                .SelectMany(stageMark => stageMark.UserTasks)
                .ToArray();
        }
    }
}
