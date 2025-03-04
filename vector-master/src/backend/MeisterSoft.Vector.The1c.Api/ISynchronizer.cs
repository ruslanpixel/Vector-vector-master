using System;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public interface ISynchronizer
    {
        Task SynchronizeAsync(CancellationToken stoppingToken);
        Task<TimeSpan> GetClockTimeOfSynchronization();
    }
}
