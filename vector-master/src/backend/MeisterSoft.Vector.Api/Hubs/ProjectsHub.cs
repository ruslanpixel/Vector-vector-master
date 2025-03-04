using MeisterSoft.Vector.Application.Helpers;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Hubs
{
    //todo: добавить проверки на доступ к проекту (проблема с currentUser в SignalR)
    public class ProjectsHub : Hub
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;

        public ProjectsHub(AccessToProjectChecker accessToProjectChecker)
        {
            _accessToProjectChecker = accessToProjectChecker;
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        public async Task Subscribe(Guid projectId)
        {
            //await _accessToProjectChecker.CheckAccessByProject(projectId);
            await Groups.AddToGroupAsync(Context.ConnectionId, GetProjectGroupName(projectId));
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        public async Task Unsubscribe(Guid projectId)
        {
            //await _accessToProjectChecker.CheckAccessByProject(projectId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetProjectGroupName(projectId));
        }

        public static string GetProjectGroupName(Guid projectId)
        {
            return projectId.ToString();
        }
    }
}
