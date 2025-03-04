using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Charting;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class TotalLaborAccountingClient : BaseClient
    {
        public TotalLaborAccountingClient(HttpClientFacade client) : base(client, "totalLaborAccounting")
        {

        }

        public async Task<Response<TotalLaborAccountingChartItemModel[]>> GetChart(DateTime from, DateTime to,
            TimeChartStep timeChartStep)
        {
            return await Get<TotalLaborAccountingChartItemModel[]>(
                $"chart?from={from.ToIso8601()}&to={to.ToIso8601()}&timeChartStep={timeChartStep}");
        }

        public async Task<Response<TotalLaborAccountingProjectModel[]>> GetProjects(DateTime from, DateTime to)
        {
            return await Get<TotalLaborAccountingProjectModel[]>(
                $"projects?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<TotalLaborAccountingTeamModel[]>> GetTeamsByProject(
            Guid projectId, DateTime from, DateTime to)
        {
            return await Get<TotalLaborAccountingTeamModel[]>(
                $"projects/{projectId}/teams?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<TotalLaborAccountingChartItemModel[]>> GetByProjectChart(
            Guid projectId,DateTime from, DateTime to, TimeChartStep timeChartStep)
        {
            return await Get<TotalLaborAccountingChartItemModel[]>(
                $"projects/{projectId}/chart?from={from.ToIso8601()}&to={to.ToIso8601()}" +
                $"&timeChartStep={timeChartStep}");
        }

        public async Task<Response<TotalLaborAccountingUserModel[]>> GetUsersByProjectAndTeam(
            Guid projectId, Guid teamId,DateTime from, DateTime to)
        {
            return await Get<TotalLaborAccountingUserModel[]>(
                $"projects/{projectId}/teams/{teamId}/users?from={from.ToIso8601()}&to={to.ToIso8601()}");
        }

        public async Task<Response<TotalLaborAccountingTaskModel[]>> GetTasksByProjectAndTeamAndUser(
            Guid projectId, Guid userId, Guid teamId, DateTime from, DateTime to)
        {
            return await Get<TotalLaborAccountingTaskModel[]>(
                $"projects/{projectId}/teams/{teamId}/users/{userId}/tasks?from={from.ToIso8601()}" +
                $"&to={to.ToIso8601()}");
        }
    }
}
