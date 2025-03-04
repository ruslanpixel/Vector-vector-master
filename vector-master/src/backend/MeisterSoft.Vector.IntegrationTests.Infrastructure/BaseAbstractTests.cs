using MeisterSoft.Common.IntegrationTests;
using System;
using System.Net.Http;
using Xunit;
using Xunit.Abstractions;

[assembly: CollectionBehavior(MaxParallelThreads = -1)]

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public abstract class BaseAbstractTests : IDisposable
    {
        private readonly HttpClient client;
        private readonly ActIndicator actIndicator;

        protected readonly ClientsWrapper api;

        protected BaseAbstractTests(ITestOutputHelper testOutputHelper,
            Action<BaseAbstractTests> action = null)
        {
            action?.Invoke(this);

            Init();

            actIndicator = new ActIndicator();

            client = ResolveHttpClient();

            var testLogger = new XUnitOutputTestLogger(testOutputHelper);
            api = new ClientsWrapper(client, testLogger, actIndicator);
        }

        //todo: не очень нравится этот вариант
        protected virtual void Init()
        {

        }

        protected abstract HttpClient ResolveHttpClient();

        public virtual void Dispose()
        {
            client?.Dispose();
        }

        /// <summary>
        ///     До вызова: если запрос возвращает отличный от 2xx код, то бросается ошибка.
        ///     После вызова: допустимы любые коды.
        /// </summary>
        protected void ActStarted()
        {
            actIndicator.ActStarted();
        }
    }
}
