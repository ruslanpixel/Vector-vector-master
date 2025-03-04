using MeisterSoft.Vector.Application.Helpers;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Hubs
{
    //todo: добавить проверки на доступ к проекту (проблема с currentUser в SignalR)
    public class StagesHub : Hub
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;

        public StagesHub(
            AccessToProjectChecker accessToProjectChecker)
        {
            _accessToProjectChecker = accessToProjectChecker;
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        public async Task Subscribe(Guid stageId)
        {
            //await _accessToProjectChecker.CheckAccessByStage(stageId);

            await Groups.AddToGroupAsync(Context.ConnectionId, GetStageGroupName(stageId));
        }

        [PermissionBasedAuthorize(Permissions.ProjectEconomicData.Read)]
        public async Task Unsubscribe(Guid stageId)
        {
            //await _accessToProjectChecker.CheckAccessByStage(stageId);

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetStageGroupName(stageId));
        }

        public static string GetStageGroupName(Guid stageId)
        {
            return stageId.ToString();
        }
    }
}
