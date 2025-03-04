using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Events.Base;
using MeisterSoft.Vector.Infrastructure.Queue;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Filters
{
    public class DomainEventsPublisherFilter : IAsyncActionFilter
    {
        private readonly IDomainEventContainer _domainEventContainer;
        private readonly IBackgroundTaskQueue _queue;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IServiceProvider _serviceProvider;

        public DomainEventsPublisherFilter(
            IDomainEventContainer domainEventContainer,
            IBackgroundTaskQueue queue,
            IServiceScopeFactory serviceScopeFactory,
            IServiceProvider serviceProvider)
        {
            _domainEventContainer = domainEventContainer;
            _queue = queue;
            _serviceScopeFactory = serviceScopeFactory;
            _serviceProvider = serviceProvider;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var executedContext = await next.Invoke();

            if (executedContext.Exception != null)
                return;

            foreach (DomainEvent domainEvent in _domainEventContainer.Events)
            {
                if (domainEvent is IScopeDomainEvent)
                {
                    await CreateAndInvokeDomainEventHandler(_serviceProvider, domainEvent);
                    continue;
                }

                _queue.QueueBackgroundWorkItem(async token =>
                {
                    using (var scope = _serviceScopeFactory.CreateScope())
                        await CreateAndInvokeDomainEventHandler(scope.ServiceProvider, domainEvent);
                });
            }
        }

        private async Task CreateAndInvokeDomainEventHandler(IServiceProvider serviceProvider, DomainEvent domainEvent)
        {
            Type handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            object handlerObj = serviceProvider.GetService(handlerType);
            MethodInfo handleMethod = handlerType.GetMethod(nameof(IDomainEventHandler<DomainEvent>.Handle));
            await (Task)handleMethod.Invoke(handlerObj, new object[] { domainEvent });
        }
    }
}
