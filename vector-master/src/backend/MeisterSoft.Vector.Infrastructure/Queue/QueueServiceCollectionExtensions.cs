using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Infrastructure.Queue
{
    public static class QueueServiceCollectionExtensions
    {
        public static IServiceCollection AddQueue(this IServiceCollection services)
        {
            services.AddHostedService<QueuedHostedService>();
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();

            services.AddScoped<IDomainEventPublisher, IDomainEventContainer, DomainEventPublisher>();

            return services;
        }
    }
}
