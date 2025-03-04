using Microsoft.AspNetCore.TestHost;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public class SharedTestsFixture
    {
        public TestServer Server;

        public TestUserManager Users { get; } = new TestUserManager();

        public SharedTestsFixture()
        {
            Server = InMemoryTestServerFactory.CreateInMemoryTestServer(Users);
        }
    }
}