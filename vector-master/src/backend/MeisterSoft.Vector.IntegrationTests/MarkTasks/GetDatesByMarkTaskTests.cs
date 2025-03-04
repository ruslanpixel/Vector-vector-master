using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.DateComments;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkTasks
{
    public sealed class GetDatesByMarkTaskTests : BaseTests
    {
        private TaskModel markTask;
        private Guid userTaskId;

        private TestUser user;

        public GetDatesByMarkTaskTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            user = Users.Tester;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var teamId = await api.CreateTeamWithUsers(user.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, user.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            userTaskId = await api.UserTasks.AttachUserToTask(user, markTask).Value();
        }

        [Fact]
        public async Task DayHasAllAttributes_AllAtrributesEqualToExpected()
        {
            // Arrange 
            var plannedMinutes = 240;
            var actualMinutes = 120;
            var status = TimesheetStatus.Accepted;
            var expectedCommentsCount = 1;

            var date = new DateTime(1992, 12, 27);

            await api.UserTasks.SetPlannedTime(markTask, user, plannedMinutes, date);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.SetActualTime(markTask, user, userTaskId, actualMinutes, date);
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                UserId = user.Id,
                Status = status,
                TaskId = markTask.Id,
                Days = new[] { date }
            });
            await api.DateComments.CreateComment(new CreateDateCommentModel 
            {
                Date = date,
                UserTaskId = userTaskId,
                Text = "anyMessage"
            });

            // Act
            var response = await api.Tasks.GetDates(markTask.Id);

            // Assert
            response.Ok();

            var taskDate = response.Value.Dates.First(tDate => tDate.Date == date);

            Assert.Equal(plannedMinutes, taskDate.PlannedMinutes);
            Assert.Equal(actualMinutes, taskDate.ActualMinutes);
            Assert.Equal(status, taskDate.Status);
            Assert.Equal(status, taskDate.Status);
            Assert.Equal(expectedCommentsCount, taskDate.CommentsCount);
        }      
    }
}
