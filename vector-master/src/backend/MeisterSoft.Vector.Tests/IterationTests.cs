using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;
using System;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class IterationTests
    {
        [Fact]
        public void Create_NoralArguments_Created()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.NotNull(iteration);
        }

        [Fact]
        public void Create_TaskIsNull_TrownException()
        {
            // Arrange
            StageTask task = null;
            CheckList checkList = CheckList.GetDefault();

            // Act
            Action action = () => new Iteration(task, checkList);

            // Assert
            Assert.Throws<ArgumentNullException>(action);
        }

        [Fact]
        public void Create_CheckListIsNull_TrownException()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = null;

            // Act
            Action action = () => new Iteration(task, checkList);

            // Assert
            Assert.Throws<ArgumentNullException>(action);
        }

        [Fact]
        public void AfterCreate_EqualsToExpected_Task()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.Equal(task, iteration.Task);
        }

        [Fact]
        public void AfterCreate_EqualsToExpected_TaskId()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.Equal(task.Id, iteration.TaskId);
        }

        [Fact]
        public void AfterCreate_Comments_NotNullAndEmpty()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.Empty(iteration.Comments);
        }

        [Fact]
        public void AfterCreate_CheckList_NotNull()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.NotNull(iteration.CheckList);
        }

        [Fact]
        public void AfterCreate_ActiveStatus_IsActived()
        {
            // Arrange
            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();

            // Act
            Iteration iteration = new Iteration(task, checkList);

            // Assert
            Assert.Equal(IterationActiveStatus.Actived, iteration.ActiveStatus);
        }

        [Fact]
        public void AddComment_ActiveIteration_CommentContainedInComments()
        {
            // Arrange
            string text = "Text";

            StageTask task = new StageTask();
            CheckList checkList = CheckList.GetDefault();
            Iteration iteration = new Iteration(task, checkList);


            // Act
            var comment = iteration.AddComment(text);

            // Assert
            Assert.Contains(comment, iteration.Comments);
        }
    }
}
