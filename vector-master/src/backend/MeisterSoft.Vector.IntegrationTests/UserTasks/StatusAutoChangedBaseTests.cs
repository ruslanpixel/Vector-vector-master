using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public abstract class StatusAutoChangedBaseTests : BaseTests
    {
        protected const int tasksCountToCreate = 2;
        protected const string normalMessage = "message";

        protected readonly DateTime date;
        protected readonly int hours = 3;

        protected Guid projectId;
        protected Guid stageId;
        protected Guid[] taskIds;
        protected Guid serviceTaskId;

        protected Guid firstTaskId;
        protected Guid secondTaskId;

        protected Guid userId;

        public StatusAutoChangedBaseTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            Guid teamId = await api.CreateTeamWithUsers(userId);
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });


            projectId = await api.Projects.CreateProject(counterpartyId).Id();
            stageId = await api.Stages.CreateStage(projectId).Id();
            var stageMark = await api.Stages.CreateStageMark(stageId, mark.Id).Value();

            taskIds = await CreateManyTasks(stageMark.Id);
          
            
            serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();

            foreach (Guid taskId in taskIds)
                await api.UserTasks.AttachUserToTask(userId, taskId);

            await api.UserTasks.AttachUserToTask(userId, serviceTaskId);

            firstTaskId = taskIds[0];
            secondTaskId = taskIds[1];
        }

        protected async Task ChangeStatus(Guid taskId, UserTaskStatus status)
        {
            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = taskId,
                Status = status,
                Message = normalMessage
            });
        }

        protected async Task SetActualTime(Guid taskId)
        {
            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                Minutes = hours,
                TaskId = taskId,
                UserId = userId,
                Date = date
            });
        }

        protected async Task<Dictionary<Guid, UserTaskStatus>> GetStatusesByTaskIds(Guid[] taskIds, Guid serviceTaskId)
        {
            Dictionary<Guid, UserTaskStatus> statusesByTaskId = new Dictionary<Guid, UserTaskStatus>();

            UserTaskStatus status;
            foreach (var taskId in taskIds)
            {
                status = (await api.UserTasks.GetUserTaskStatus(taskId, userId).Value()).Status;
                statusesByTaskId.Add(taskId, status);
            }
            status = (await api.UserTasks.GetUserTaskStatus(serviceTaskId, userId).Value()).Status;
            statusesByTaskId.Add(serviceTaskId, status);

            return statusesByTaskId;
        }

        private async Task<Guid[]> CreateManyTasks(Guid stageMarkId, int tasksCount = tasksCountToCreate)
        {
            var taskIds = new List<Guid>();

            for (int i = 0; i < tasksCount; i++)
            {
                Guid taskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
                taskIds.Add(taskId);
            }

            return taskIds.ToArray();
        }
    }
}
