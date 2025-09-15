using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.DAL.ORM;
using PlanetCoreNative.Domain.BLL.Agents.Workers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.DataSynchronizer
{
    internal class Agent : BaseWorkerAgent
    {
        internal Agent(DbContextOptions<PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions, TimeSpan interval) : base(planetCoreNativeDBContextOptions, interval)
        {
        }
        protected override async Task BaseFunctionAsync(CancellationToken cancellationToken)
        {
            //var backgroundTask = Task.Run(async () =>
            //{
                var service = new Service(PlanetCoreNativeDBContextOptions);
                await service.SyncDatabaseDataAsync(cancellationToken);
            //});
            //await backgroundTask;
            await base.BaseFunctionAsync(cancellationToken);
        }
    }
}
