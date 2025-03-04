using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using MeisterSoft.Vector.Infrastructure;
using MeisterSoft.Vector.Api.Extensions;

namespace MeisterSoft.Vector.Api
{
    public class Program
    {
        private static readonly long maxRequestBodySizeInBytes = (long)(1024 * 1024 * 1024 * 1.5); // 1.5 Gb

        public static async Task Main(string[] args)
        {
            var host = CreateWebHostBuilder(args)
                .Build()
                .MigrateDatabase<DefaultContext>();

            await host.InitializeDatabase();
            await host.InitializeAuth();

            await host.SyncCryptoManagerKeys();
            await host.MigrateDocumentsFromDatabaseToMinio();
            await host.MigrateTeamIdsOnUserTasks();
            await host.MigrateChangeAllRolesTypeToSystem();
         
            host.Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
                .UseStartup<Startup>()
                .ConfigureKestrel(o => o.Limits.MaxRequestBodySize = maxRequestBodySizeInBytes);
    }
}
