using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public abstract class BaseSharedTests : BaseAbstractTests, IAsyncLifetime
    {
        protected Guid counterpartyId;

        private SharedTestsFixture sharedTestsFixture;

        public TestUserManager Users => sharedTestsFixture.Users;

        protected BaseSharedTests(ITestOutputHelper testOutputHelper,
            SharedTestsFixture sharedTestsFixture) : base(testOutputHelper,
                (t) => ((BaseSharedTests)t).sharedTestsFixture = sharedTestsFixture)
        {

        }

        protected sealed override HttpClient ResolveHttpClient()
        {
            return sharedTestsFixture.Server.CreateClient();
        }

        public virtual async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();
        }

        public virtual async Task DisposeAsync()
        {
            await Task.CompletedTask;
        }
    }
}
