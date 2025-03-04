using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class LaborAccountingClientExtensions
    {
        public static async Task<Response<TaskCardsListModel>> GetTaskCards(
            this LaborAccountingClient laborAccountingClient,
            Guid[] projectIds = null,
            Guid[] stageMarkIds = null,
            Guid[] authorIds = null,
            DateRangeModel duration = null)
        {
            var getTaskCardsFiltersModel = new GetTaskCardsFiltersModel
            {
                ProjectIds = projectIds,
                MarkIds = stageMarkIds,
                AuthorIds = authorIds,
                Duration = duration
            };

            return await laborAccountingClient.GetTaskCards(getTaskCardsFiltersModel);
        }
    }
}
