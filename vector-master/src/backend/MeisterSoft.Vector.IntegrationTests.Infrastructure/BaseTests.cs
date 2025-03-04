using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Microsoft.AspNetCore.TestHost;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public abstract class BaseTests : BaseAbstractTests, IAsyncLifetime, IDisposable
    {
        protected Guid counterpartyId;

        private TestServer server;

        protected readonly VectorData data = new VectorData();

        protected TestUserManager Users { get; } = new TestUserManager();

        public BaseTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
        
        }

        protected sealed override void Init()
        {
            server = InMemoryTestServerFactory.CreateInMemoryTestServer(Users);
        }

        protected sealed override HttpClient ResolveHttpClient()
        {
            return server.CreateClient();
        }

        public override void Dispose()
        {
            base.Dispose();
            server?.Dispose();
        }

        public virtual async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            await api.Calendar.SetScheme(data.Calendar.Scheme1);
        }

        public virtual async Task DisposeAsync()
        {
            await Task.CompletedTask;
        }
    }
}
