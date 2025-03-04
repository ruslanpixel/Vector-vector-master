using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public static class MigrationDocumentsToMinioExtensions
    {
        public static async Task<IWebHost> MigrateDocumentsFromDatabaseToMinio(this IWebHost webHost)
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    var migrator = scope.ServiceProvider.GetRequiredService<DocumentsToMinioMigrator>();

                    await migrator.MigrateAsync();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while migrating documents from database to minio");

                    throw;
                }
            }

            return webHost;
        }
    }
}
