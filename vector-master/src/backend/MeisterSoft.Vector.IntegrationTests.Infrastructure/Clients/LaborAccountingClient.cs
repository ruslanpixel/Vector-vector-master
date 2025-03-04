using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class LaborAccountingClient : BaseClient
    {
        public LaborAccountingClient(HttpClientFacade client) : base(client, "laborAccounting")
        {

        }

        public async Task<Response<TaskCardsListModel>> GetTaskCards(
            GetTaskCardsFiltersModel getTaskCardsFiltersModel)
        {
            return await Post<TaskCardsListModel>($"tasks", getTaskCardsFiltersModel);
        }

        public async Task<Response<TaskCardInfoModel>> GetTaskCardInfo(Guid userTaskId, DateTime date)
        {
            return await Get<TaskCardInfoModel>($"tasks/info?userTaskId={userTaskId}&date={date.ToIso8601()}");
        }
    }
}
