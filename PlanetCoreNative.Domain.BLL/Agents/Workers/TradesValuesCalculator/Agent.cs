using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.DAL.ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.TradesValuesCalculator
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
                await service.CalculateTradesValuesAsync(cancellationToken);
            //});
            //await backgroundTask;
            await base.BaseFunctionAsync(cancellationToken);
        }
    }
}
