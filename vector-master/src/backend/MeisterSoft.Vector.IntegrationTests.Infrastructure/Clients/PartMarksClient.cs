using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.PartMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class PartMarksClient : BaseClient
    {
        public PartMarksClient(HttpClientFacade client) : base(client, "partmarks")
        {

        }

        public async Task<Response<PartMarkModel>> GetPartMarkById(Guid partMarkId)
        {
            return await Get<PartMarkModel>($"{partMarkId}");
        }
    }
}
