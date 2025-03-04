using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests
{
    /// <summary>
    /// Этот класс должен лежать в той сборке где тесты
    /// </summary>
    [CollectionDefinition(Name)]
    public class SharedCollectionDefinition : ICollectionFixture<SharedTestsFixture>
    {
        public const string Name = "Shared collection";
    }
}
