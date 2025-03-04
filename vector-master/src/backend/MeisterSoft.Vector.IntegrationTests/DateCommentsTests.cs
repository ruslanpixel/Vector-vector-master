using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.DateComments;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class DateCommentsTests : BaseSharedTests
    {
        private readonly string message = "expectedMessage";
        private readonly DateTime date = DateTime.Now;
        private readonly TestUser teamleader;
        private readonly TestUser employee;

        private TaskModel task;
        private Guid userTaskId;

        public DateCommentsTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {
            teamleader = Users.Tester;
            employee = Users.Employee1;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var teamId = await api.CreateTeamWithUsers(teamleader.Id, employee.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            task = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            userTaskId = await api.UserTasks.AttachUserToTask(employee, task).Value();
        }

        [Fact]
        public async Task CreateDateComment_AsEmployee_DateCommentCreated()
        {
            // Arrange
            await api.Auth.Login(employee);

            // Act
            var response = await api.DateComments.CreateComment(userTaskId, date, message);

            // Assert
            response.Ok();

            var createdComment = response.Value;

            AssertCreatedComment(createdComment, employee);
        }

        [Fact]
        public async Task CreateDateComment_AsTeamleader_DateCommentCreated()
        {
            // Arrange
            await api.Auth.Login(teamleader);

            // Act
            var response = await api.DateComments.CreateComment(userTaskId, date, message);

            // Assert
            response.Ok();

            var createdComment = response.Value;

            AssertCreatedComment(createdComment, teamleader);
        }

        [Fact]
        public async Task GetCommentsAsEmployee_AfterCreateCommentsBothUsers_AllCommentsExists()
        {
            // Arrange
            await api.Auth.Login(teamleader);
            var commentByTeamleader
                = await api.DateComments.CreateComment(userTaskId, date, message).Value();

            await api.Auth.Login(employee);
            var commentByEmployee
                = await api.DateComments.CreateComment(userTaskId, date, message).Value();

            // Act
            await api.Auth.Login(employee);

            var response = await api.DateComments.GetComments(userTaskId, date);

            // Assert
            response.Ok();

            var comments = response.Value;

            Assert.Contains(comments, c => c.Id == commentByTeamleader.Id);
            Assert.Contains(comments, c => c.Id == commentByEmployee.Id);
        }

        [Fact]
        public async Task GetCommentsAsTeamleader_AfterCreateCommentsBothUsers_AllCommentsExists()
        {
            // Arrange
            await api.Auth.Login(teamleader);
            var commentByTeamleader
                = await api.DateComments.CreateComment(userTaskId, date, message).Value();

            await api.Auth.Login(employee);
            var commentByEmployee
                = await api.DateComments.CreateComment(userTaskId, date, message).Value();

            // Act
            await api.Auth.Login(teamleader);

            var response = await api.DateComments.GetComments(userTaskId, date);

            // Assert
            response.Ok();

            var comments = response.Value;

            Assert.Contains(comments, c => c.Id == commentByTeamleader.Id);
            Assert.Contains(comments, c => c.Id == commentByEmployee.Id);
        }

        [Fact]
        public async Task GetComments_AfterAddComment_ExpectedCommentsDataEqualToExpected()
        {
            // Arrange
            var comment = await api.DateComments.CreateComment(userTaskId, date, message).Value();

            // Act
            var comments = await api.DateComments.GetComments(userTaskId, date).Value();

            // Assert
            var existsComment = comments.First(c => c.Id == comment.Id);

            Assert.Equal(message, existsComment.Text);
            Assert.NotEqual(default, existsComment.CreatedDate);
            Assert.Equal(teamleader.Id, existsComment.CreatedById);
        }

        private void AssertCreatedComment(DateCommentModel createdComment, 
            TestUser expectedCreaterUser)
        {
            Assert.NotEqual(Guid.Empty, createdComment.Id);
            Assert.Equal(task.Id, createdComment.TaskId);
            Assert.Equal(message, createdComment.Text);
            Assert.Equal(employee.Id, createdComment.UserId);
            Assert.Equal(userTaskId, createdComment.UserTaskId);
            Assert.NotEqual(default, createdComment.CreatedDate);
            Assert.Equal(expectedCreaterUser.Id, createdComment.CreatedById);
            Assert.Equal(date.Date, createdComment.Date.Date);
        }
    }
}
