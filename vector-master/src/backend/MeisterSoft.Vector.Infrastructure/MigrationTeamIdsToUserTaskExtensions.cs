using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public static class MigrationTeamIdsToUserTaskExtensions
    {
        public static async Task<IWebHost> MigrateTeamIdsOnUserTasks(this IWebHost webHost)
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    var migrator = scope.ServiceProvider.GetRequiredService<TeamIdsOnUserTasksMigrator>();

                    await migrator.MigrateAsync();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while migrating TeamIds to UserTasks");

                    throw;
                }
            }

            return webHost;
        }
    }
}
