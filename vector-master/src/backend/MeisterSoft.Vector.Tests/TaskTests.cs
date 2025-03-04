using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class TaskTests
    {
        private Guid userId = Guid.NewGuid();
        private Guid teamId = Guid.NewGuid();

        [Fact]
        public void ChangeUserTaskStatusFromInProgressToReview_CreatedNewIteration()
        {
            // Arrange
            Folder folder = new Folder("folder");
            Mark mark = new Mark(folder, "title", "description", new Guid[0]);
            Stage stage = new Stage();
            ICreateStageMarkDto dto = new CreateMarkOnStageModel
            {
                MarkId = mark.Id,
                DateRange = new DateRangeModel
                {
                    Start = default(DateTime),
                    End = default(DateTime)
                },
                DocumentIds = new Guid[0],
                Description = null,
                Labor = 0,
                Values = new ParameterValueModel[0]
            };
            dto.Mark = mark;
            var stageMark = new StageMark(stage, dto, new Guid[0], Guid.Empty);

            StageTask task = new StageTask();
            task.Name = "TaskName";
            task.UserTasks = new List<UserTask>();
            task.StageMarkId = stageMark.Id;
            task.StageMark = stageMark;
            task.Iterations = new List<Iteration>();

            task.AttachUser(userId, Guid.Empty, teamId);

            task.ChangeUserTaskStatus(userId, UserTaskStatus.InProgress, null);

            // Act
            task.ChangeUserTaskStatus(userId, UserTaskStatus.InReview, null);

            // Assert
            Assert.Single(task.Iterations);
        }

        [Fact]
        public void ChangeUserTaskStatusFromInProgressToReview_IterationStatusIsActive()
        {
            // Arrange
            Folder folder = new Folder("folder");
            Mark mark = new Mark(folder, "title", "description", new Guid[0]);
            Stage stage = new Stage();
            ICreateStageMarkDto dto = new CreateMarkOnStageModel
            {
                MarkId = mark.Id,
                DateRange = new DateRangeModel
                {
                    Start = default(DateTime),
                    End = default(DateTime)
                },
                DocumentIds = new Guid[0],
                Description = null,
                Labor = 0,
                Values = new ParameterValueModel[0]
            };
            dto.Mark = mark;
            var stageMark = new StageMark(stage, dto, new Guid[0], Guid.Empty);

            StageTask task = new StageTask();
            task.Name = "TaskName";
            task.UserTasks = new List<UserTask>();
            task.StageMarkId = stageMark.Id;
            task.StageMark = stageMark;
            task.Iterations = new List<Iteration>();

            task.AttachUser(userId, Guid.Empty, teamId);

            task.ChangeUserTaskStatus(userId, UserTaskStatus.InProgress, null);

            // Act
            task.ChangeUserTaskStatus(userId, UserTaskStatus.InReview, null);

            // Assert
            Assert.Equal(IterationActiveStatus.Actived, task.Iterations.First().ActiveStatus);
        }

        [Fact]
        public void ChangeUserTaskStatusFromInProgressToReview_MarkWithoutCheckList_IterationContainsDefaultCheckList()
        {
            // Arrange
            var expectedDefaultCheckList = CheckList.GetDefault();
            Folder folder = new Folder("folder");
            Mark mark = new Mark(folder, "title", "description", new Guid[0]);
            Stage stage = new Stage();
            ICreateStageMarkDto dto = new CreateMarkOnStageModel
            {
                MarkId = mark.Id,
                DateRange = new DateRangeModel
                {
                    Start = default(DateTime),
                    End = default(DateTime)
                },
                DocumentIds = new Guid[0],
                Description = null,
                Labor = 0,
                Values = new ParameterValueModel[0]
            };
            dto.Mark = mark;
            var stageMark = new StageMark(stage, dto, new Guid[0], Guid.Empty);

            StageTask task = new StageTask();
            task.Name = "TaskName";
            task.UserTasks = new List<UserTask>();
            task.StageMarkId = stageMark.Id;
            task.StageMark = stageMark;
            task.Iterations = new List<Iteration>();

            task.AttachUser(userId, Guid.Empty, teamId);

            task.ChangeUserTaskStatus(userId, UserTaskStatus.InProgress, null);

            // Act
            task.ChangeUserTaskStatus(userId, UserTaskStatus.InReview, null);

            // Assert

            //todo: сравнивать полностью модели
            Assert.Equal(expectedDefaultCheckList.Items.Length, task.Iterations.First().CheckList.Items.Length);
            Assert.Equal(expectedDefaultCheckList.InspectorsOrder.Length, task.Iterations.First().CheckList.InspectorsOrder.Length);
        }
    }
}
