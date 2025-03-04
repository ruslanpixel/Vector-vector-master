using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public static class TaskCardModelDictionaryAssertExtensions
    {
        public static void Contains(this Response<TaskCardsListModel> response,
            params TaskModel[] tasks)
        {
            var taskIds = SelectIds(tasks);
            response.Contains(taskIds);
        }

        public static void Contains(this Response<TaskCardsListModel> response,
            params Guid[] taskIds)
        {
            var actualTaskIds = SelectIds(response);

            Assert.Contains(actualTaskIds, filter: actualTaskId => taskIds.Any(taskId => taskId == actualTaskId));
        }

        public static void DoesNotContain(this Response<TaskCardsListModel> response,
            params TaskModel[] tasks)
        {
            var taskIds = SelectIds(tasks);
            response.DoesNotContain(taskIds);
        }

        public static void DoesNotContain(this Response<TaskCardsListModel> response,
            params Guid[] taskIds)
        {
            var actualTaskIds = SelectIds(response);
            Assert.DoesNotContain(actualTaskIds,
                filter: actualTaskId => taskIds.Any(taskId => taskId == actualTaskId));
        }

        private static Guid[] SelectIds(TaskModel[] tasks)
        {
            return tasks
                .Select(expectedTask => expectedTask.Id)
                .ToArray();
        }

        private static Guid[] SelectIds(Response<TaskCardsListModel> response)
        {
            return response.Value.Tasks
                .SelectMany(taskCards => taskCards.Value)
                .Select(taskCard => taskCard.Id)
                .ToArray();
        }
    }
}
