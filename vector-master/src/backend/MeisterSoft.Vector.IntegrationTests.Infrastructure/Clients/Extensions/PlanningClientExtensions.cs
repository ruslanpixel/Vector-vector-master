using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Planning;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class PlanningClientExtensions
    {
        public static async Task<Response<PlanningModel>> GetPlanning(this PlanningClient planningClient)
        {
            DateTime from = ModelFactory.DefaultStartDate;
            DateTime to = ModelFactory.DefaultEndDate;

            return await planningClient.GetPlanning(new PlannedFiltersModel
            {
                Duration = new Application.Models.DateRangeModel
                {
                    Start = from, 
                    End = to
                }
            });
        }
    }
}
